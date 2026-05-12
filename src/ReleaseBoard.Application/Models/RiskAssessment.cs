using ReleaseBoard.Domain.Enums;

namespace ReleaseBoard.Application.Models;

public sealed record RiskAssessment(int Score, RiskLevel Level, IReadOnlyList<string> Drivers);