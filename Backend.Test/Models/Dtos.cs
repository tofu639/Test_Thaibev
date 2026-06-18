namespace Backend.Test.Models;

public class PersonCreateRequest
{
    public string FullName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Address { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginRequest
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public LoginResponse(string token, string userName)
    {
        Token = token;
        UserName = userName;
    }

    public string Token { get; set; }
    public string UserName { get; set; }
}

public class DecisionRequest
{
    public string Reason { get; set; } = string.Empty;
}

public class ProfileCreateRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string Occupation { get; set; } = string.Empty;
    public string ProfileBase64 { get; set; } = string.Empty;
}

public class ProductCodeRequest
{
    public string Code { get; set; } = string.Empty;
}

public class QuestionCreateRequest
{
    public string Text { get; set; } = string.Empty;
    public string CorrectChoiceKey { get; set; } = string.Empty;
    public List<ChoiceRequest> Choices { get; set; } = [];
}

public class ChoiceRequest
{
    public ChoiceRequest()
    {
    }

    public ChoiceRequest(string key, string text)
    {
        Key = key;
        Text = text;
    }

    public string Key { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
}

public class CommentCreateRequest
{
    public string DisplayName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class QuizSubmitRequest
{
    public string ExamineeName { get; set; } = string.Empty;
    public Dictionary<int, string> Answers { get; set; } = [];
}
