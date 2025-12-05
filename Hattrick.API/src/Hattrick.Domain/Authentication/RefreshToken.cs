using Domaincrafters.Domain;
using Hattrick.Domain.Authentication;
using System;

public sealed class RefreshTokenId(string? id = "") : UuidEntityId(id);

public class RefreshToken : Entity<RefreshTokenId>
{
	public UserId UserId { get; private set; }
    public User User { get; private set; } = null!;
    public string Token { get; private set; } = string.Empty;

    public DateTime ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public bool IsRevoked { get; private set; }
    public bool IsUsed { get; private set; }
    public bool IsActive => !IsRevoked && !IsUsed && DateTime.UtcNow < ExpiresAt;

    private RefreshToken(RefreshTokenId refreshTokenId, UserId userId, string token, DateTime expiresAt) : base(refreshTokenId)
    {
        UserId = userId;
        Token = token;
        ExpiresAt = expiresAt;

        CreatedAt = DateTime.UtcNow;
        IsRevoked = false;
    }
    public RefreshToken() : base(new RefreshTokenId())
    {
        UserId = new UserId();
        Token = string.Empty;
        ExpiresAt = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;
        IsRevoked = false;
    }

    public static RefreshToken Create(UserId userId, string token, DateTime expiresAt)
    {
        RefreshToken refreshToken = new RefreshToken(new RefreshTokenId(), userId, token, expiresAt);
        refreshToken.ValidateState();
        return refreshToken;
    }

    public void Revoke()
    {
        if (IsRevoked) return;

        IsRevoked = true;
    }

    public void Rotate(RefreshTokenId refreshTokenId)
    {
        if (IsUsed) throw new InvalidOperationException("Token already used");
        if (IsRevoked) throw new InvalidOperationException("Token is revoked");
        IsUsed = true;
    }

    public override void ValidateState()
    {
        if (string.IsNullOrWhiteSpace(Token))
        {
            throw new InvalidOperationException("Token cannot be empty.");
        }
        if (ExpiresAt <= CreatedAt)
        {
            throw new InvalidOperationException("Expiration date must be after creation date.");
        }
    }
}
