using System.ComponentModel.DataAnnotations;

namespace Shared;
internal class Dto
{
}
//put this into indiviual files in a real app
public class TodoDto
{
    public Guid TodoItemId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string CreatedAt { get; set; } = string.Empty;

    public bool IsCompleted { get; set; } = false;


}

public record CreateTodoDto
{
    public string Title { get; set; } = string.Empty;

}

public class UpdateTodoDto
{
    public Guid TodoItemId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;


}

public class UserDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRoleType? Role { get; set; }


}

public record RefreshTokenDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;

}

public class GenerateAccessTokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }

}
public class AuthenticationResponse
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
}


public class RefreshTokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public double ExpiresIn { get; set; }
}

public class GoogleAuthRequest
{
    public string Token { get; set; } = string.Empty;
}

public class AuthenticationRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class GoogleAuthenticationRequest
{
    public string Email { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
public class Constants
{
    public const string UserId = "698a3da6-5cd6-42ad-b435-4762914c8177";
    public const string CorsPolicy = "CorsPolicy";
    public const string RateLimitingPolicy = "AppPolicy";

}

public class ProductOrderDto
{
    public DateTime OrderDate { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int OrderId { get; set; }
}

public class PriceOfItemsInOrdersDto
{
    public string ProductName { get; set; } = string.Empty;
    public int Orderid { get; set; }
    public decimal Price { get; set; }
    public decimal TotalPrice { get; set; }
    public int Quantity { get; set; }
}
public class OrderTotalPriceDto
{
    public int Orderid { get; set; }

    public decimal TotalPrice { get; set; }

}


public sealed class PaginatedTodosResponse
{
    public List<TodoDto>? Todos { get; set; }
    public long TotalItemsInDbCount { get; set; }
}

