using ReleaseBoard.Application.Models;
using ReleaseBoard.Domain.Entities;

namespace ReleaseBoard.Application.Services;

public interface IRiskScoringService
{
    RiskAssessment Assess(ReleaseCandidate candidate);
}