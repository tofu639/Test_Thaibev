using Backend.Test.Data;
using Backend.Test.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Backend.Test.Controllers;

[ApiController]
[Route("api/people")]
public sealed class PeopleController(DbExamContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Person>>> Get(CancellationToken cancellationToken) =>
        await dbContext.People.OrderBy(person => person.Id).ToListAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Person>> GetById(int id, CancellationToken cancellationToken)
    {
        var person = await dbContext.People.FindAsync([id], cancellationToken);
        return person is null ? NotFound() : person;
    }

    [HttpPost]
    public async Task<ActionResult<Person>> Create(PersonCreateRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Address))
        {
            return BadRequest("Full name and address are required.");
        }

        if (request.BirthDate > DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest("Birth date cannot be in the future.");
        }

        var person = new Person
        {
            FullName = request.FullName.Trim(),
            BirthDate = request.BirthDate,
            Age = CalculateAge(request.BirthDate),
            Address = request.Address.Trim()
        };

        dbContext.People.Add(person);
        await dbContext.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = person.Id }, person);
    }

    private static int CalculateAge(DateOnly birthDate)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - birthDate.Year;
        return birthDate.AddYears(age) > today ? age - 1 : age;
    }
}

[ApiController]
[Route("api/auth")]
public sealed class AuthController(DbExamContext dbContext, IConfiguration configuration) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<object>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("User name and password are required.");
        }

        if (request.Password != request.ConfirmPassword)
        {
            return BadRequest("Password and confirm password do not match.");
        }

        var normalizedUserName = request.UserName.Trim();
        var exists = await dbContext.AppUsers.AnyAsync(user => user.UserName == normalizedUserName, cancellationToken);
        if (exists)
        {
            return Conflict("User name already exists.");
        }

        var user = new AppUser
        {
            UserName = normalizedUserName,
            PasswordHash = PasswordHashing.Hash(request.Password)
        };

        dbContext.AppUsers.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { user.Id, user.UserName });
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await dbContext.AppUsers.SingleOrDefaultAsync(item => item.UserName == request.UserName, cancellationToken);
        if (user is null || !PasswordHashing.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid user name or password.");
        }

        return new LoginResponse(CreateToken(user), user.UserName);
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<object> Me() => Ok(new { userName = User.Identity?.Name });

    private string CreateToken(AppUser user)
    {
        var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.UserName)],
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

[ApiController]
[Route("api/approvals")]
public sealed class ApprovalsController(DbExamContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ApprovalDocument>>> Get(CancellationToken cancellationToken) =>
        await dbContext.ApprovalDocuments.OrderBy(document => document.Id).ToListAsync(cancellationToken);

    [HttpPost("{id:int}/approve")]
    public Task<ActionResult<ApprovalDocument>> Approve(int id, DecisionRequest request, CancellationToken cancellationToken) =>
        Decide(id, ApprovalStatus.Approved, request, cancellationToken);

    [HttpPost("{id:int}/reject")]
    public Task<ActionResult<ApprovalDocument>> Reject(int id, DecisionRequest request, CancellationToken cancellationToken) =>
        Decide(id, ApprovalStatus.Rejected, request, cancellationToken);

    private async Task<ActionResult<ApprovalDocument>> Decide(int id, ApprovalStatus status, DecisionRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Reason))
        {
            return BadRequest("Reason is required.");
        }

        var document = await dbContext.ApprovalDocuments.FindAsync([id], cancellationToken);
        if (document is null)
        {
            return NotFound();
        }

        if (document.Status != ApprovalStatus.Pending)
        {
            return Conflict("Only pending documents can be decided.");
        }

        document.Status = status;
        document.Reason = request.Reason.Trim();
        document.DecidedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        return document;
    }
}

[ApiController]
[Route("api/profiles")]
public sealed class ProfilesController(DbExamContext dbContext) : ControllerBase
{
    [HttpGet("occupations")]
    public ActionResult<string[]> Occupations() => new[] { "Developer", "Tester", "Business Analyst", "Project Manager", "Designer" };

    [HttpPost]
    public async Task<ActionResult<object>> Create(ProfileCreateRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Phone) ||
            string.IsNullOrWhiteSpace(request.Occupation) ||
            string.IsNullOrWhiteSpace(request.ProfileBase64))
        {
            return BadRequest("All fields are required.");
        }

        if (!Regex.IsMatch(request.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            return BadRequest("Invalid email format.");
        }

        if (!Regex.IsMatch(request.Phone, @"^[0-9+\-\s]{8,20}$"))
        {
            return BadRequest("Invalid phone format.");
        }

        var profile = new ProfileRecord
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            BirthDate = request.BirthDate,
            Occupation = request.Occupation.Trim(),
            ProfileBase64 = request.ProfileBase64
        };

        dbContext.ProfileRecords.Add(profile);
        await dbContext.SaveChangesAsync(cancellationToken);
        return Ok(new { profile.Id, message = "save data success" });
    }
}

[ApiController]
[Route("api/queue")]
public sealed class QueueController(DbExamContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<object>> Get(CancellationToken cancellationToken)
    {
        var state = await dbContext.QueueStates.FindAsync([1], cancellationToken);
        return Ok(new { currentCode = state?.CurrentCode ?? "00" });
    }

    [HttpPost("next")]
    public async Task<ActionResult<object>> Next(CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var state = await dbContext.QueueStates.SingleAsync(item => item.Id == 1, cancellationToken);
        var nextCode = NextCode(state.CurrentCode);

        state.CurrentCode = nextCode;
        state.UpdatedAtUtc = DateTime.UtcNow;
        dbContext.QueueTickets.Add(new QueueTicket { Code = nextCode });

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { code = nextCode });
    }

    [HttpPost("reset")]
    public async Task<ActionResult<object>> Reset(CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var state = await dbContext.QueueStates.SingleAsync(item => item.Id == 1, cancellationToken);
        state.CurrentCode = "00";
        state.UpdatedAtUtc = DateTime.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return Ok(new { code = "00" });
    }

    private static string NextCode(string current)
    {
        if (current == "00")
        {
            return "A0";
        }

        var letter = current[0];
        var number = current[1] - '0';
        if (number < 9)
        {
            return $"{letter}{number + 1}";
        }

        return letter == 'Z' ? "A0" : $"{(char)(letter + 1)}0";
    }
}

[ApiController]
[Route("api/barcode-products")]
public sealed class BarcodeProductsController(DbExamContext dbContext) : ControllerBase
{
    private static readonly Regex CodePattern = new(@"^[A-Z0-9]{4}(-[A-Z0-9]{4}){3}$", RegexOptions.Compiled);

    [HttpGet]
    public async Task<List<BarcodeProduct>> Get(CancellationToken cancellationToken) =>
        await dbContext.BarcodeProducts.OrderBy(product => product.Id).ToListAsync(cancellationToken);

    [HttpPost]
    public async Task<ActionResult<BarcodeProduct>> Create(ProductCodeRequest request, CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        if (!CodePattern.IsMatch(code))
        {
            return BadRequest("Code must match XXXX-XXXX-XXXX-XXXX with uppercase letters or numbers.");
        }

        var product = new BarcodeProduct { Code = code };
        dbContext.BarcodeProducts.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return product;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var product = await dbContext.BarcodeProducts.FindAsync([id], cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        dbContext.BarcodeProducts.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}

[ApiController]
[Route("api/qr-products")]
public sealed class QrProductsController(DbExamContext dbContext) : ControllerBase
{
    private static readonly Regex CodePattern = new(@"^[A-Z0-9]{5}(-[A-Z0-9]{5}){5}$", RegexOptions.Compiled);

    [HttpGet]
    public async Task<List<QrProduct>> Get(CancellationToken cancellationToken) =>
        await dbContext.QrProducts.OrderBy(product => product.Id).ToListAsync(cancellationToken);

    [HttpPost]
    public async Task<ActionResult<QrProduct>> Create(ProductCodeRequest request, CancellationToken cancellationToken)
    {
        var code = request.Code.Trim().ToUpperInvariant();
        if (!CodePattern.IsMatch(code))
        {
            return BadRequest("Code must match XXXXX-XXXXX-XXXXX-XXXXX-XXXXX-XXXXX with uppercase letters or numbers.");
        }

        var exists = await dbContext.QrProducts.AnyAsync(product => product.Code == code, cancellationToken);
        if (exists)
        {
            return Conflict("QR product code must be unique.");
        }

        var product = new QrProduct { Code = code };
        dbContext.QrProducts.Add(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return product;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var product = await dbContext.QrProducts.FindAsync([id], cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        dbContext.QrProducts.Remove(product);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}

[ApiController]
[Route("api/questions")]
public sealed class QuestionsController(DbExamContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<List<ExamQuestion>> Get(CancellationToken cancellationToken) =>
        await dbContext.ExamQuestions.OrderBy(question => question.Number).ToListAsync(cancellationToken);

    [HttpPost]
    public async Task<ActionResult<ExamQuestion>> Create(QuestionCreateRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Text) || request.Choices.Count < 2)
        {
            return BadRequest("Question text and at least two choices are required.");
        }

        if (!request.Choices.Any(choice => choice.Key == request.CorrectChoiceKey))
        {
            return BadRequest("Correct choice key must exist in choices.");
        }

        var nextNumber = await dbContext.ExamQuestions.AnyAsync(cancellationToken)
            ? await dbContext.ExamQuestions.MaxAsync(question => question.Number, cancellationToken) + 1
            : 1;

        var question = new ExamQuestion
        {
            Number = nextNumber,
            Text = request.Text.Trim(),
            CorrectChoiceKey = request.CorrectChoiceKey.Trim(),
            ChoicesJson = JsonSerializer.Serialize(request.Choices)
        };

        dbContext.ExamQuestions.Add(question);
        await dbContext.SaveChangesAsync(cancellationToken);
        return question;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var question = await dbContext.ExamQuestions.FindAsync([id], cancellationToken);
        if (question is null)
        {
            return NotFound();
        }

        dbContext.ExamQuestions.Remove(question);
        await dbContext.SaveChangesAsync(cancellationToken);

        var questions = await dbContext.ExamQuestions.OrderBy(item => item.Number).ToListAsync(cancellationToken);
        for (var index = 0; index < questions.Count; index++)
        {
            questions[index].Number = -(index + 1);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        for (var index = 0; index < questions.Count; index++)
        {
            questions[index].Number = index + 1;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}

[ApiController]
[Route("api/comments")]
public sealed class CommentsController(DbExamContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<List<CommentEntry>> Get(CancellationToken cancellationToken) =>
        await dbContext.CommentEntries.OrderBy(comment => comment.Id).ToListAsync(cancellationToken);

    [HttpPost]
    public async Task<ActionResult<CommentEntry>> Create(CommentCreateRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName) || string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest("Display name and message are required.");
        }

        var comment = new CommentEntry { DisplayName = request.DisplayName.Trim(), Message = request.Message.Trim() };
        dbContext.CommentEntries.Add(comment);
        await dbContext.SaveChangesAsync(cancellationToken);
        return comment;
    }
}

[ApiController]
[Route("api/quiz")]
public sealed class QuizController(DbExamContext dbContext) : ControllerBase
{
    [HttpGet("questions")]
    public async Task<List<ExamQuestion>> GetQuestions(CancellationToken cancellationToken)
    {
        await SeedQuestionsIfEmpty(cancellationToken);
        return await dbContext.ExamQuestions.OrderBy(question => question.Number).ToListAsync(cancellationToken);
    }

    [HttpPost("submit")]
    public async Task<ActionResult<object>> Submit(QuizSubmitRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ExamineeName))
        {
            return BadRequest("Examinee name is required.");
        }

        await SeedQuestionsIfEmpty(cancellationToken);
        var questions = await dbContext.ExamQuestions.ToListAsync(cancellationToken);
        var score = questions.Count(question =>
            request.Answers.TryGetValue(question.Id, out var answer) &&
            string.Equals(answer, question.CorrectChoiceKey, StringComparison.OrdinalIgnoreCase));

        var submission = new QuizSubmission
        {
            ExamineeName = request.ExamineeName.Trim(),
            Score = score,
            TotalQuestions = questions.Count
        };

        dbContext.QuizSubmissions.Add(submission);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Ok(new { submission.Id, submission.ExamineeName, submission.Score, submission.TotalQuestions });
    }

    private async Task SeedQuestionsIfEmpty(CancellationToken cancellationToken)
    {
        if (await dbContext.ExamQuestions.AnyAsync(cancellationToken))
        {
            return;
        }

        dbContext.ExamQuestions.AddRange(
            new ExamQuestion
            {
                Number = 1,
                Text = "Which framework is used for the frontend?",
                CorrectChoiceKey = "A",
                ChoicesJson = JsonSerializer.Serialize(new[] { new ChoiceRequest("A", "Vue"), new ChoiceRequest("B", "Angular"), new ChoiceRequest("C", "React") })
            },
            new ExamQuestion
            {
                Number = 2,
                Text = "Which authentication token type is required?",
                CorrectChoiceKey = "B",
                ChoicesJson = JsonSerializer.Serialize(new[] { new ChoiceRequest("A", "Session"), new ChoiceRequest("B", "JWT"), new ChoiceRequest("C", "Basic") })
            });

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

internal static class PasswordHashing
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string storedHash)
    {
        var parts = storedHash.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations))
        {
            return false;
        }

        var salt = Convert.FromBase64String(parts[1]);
        var expectedHash = Convert.FromBase64String(parts[2]);
        var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedHash.Length);
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}
