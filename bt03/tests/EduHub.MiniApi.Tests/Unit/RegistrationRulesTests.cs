using EduHub.MiniApi.Rules;

namespace EduHub.MiniApi.Tests.Unit;

/// <summary>3.1: unit tests for the pure rules in RegistrationRules (no database, no HTTP).</summary>
public class RegistrationRulesTests
{
    // Example (given): one [Fact] written with the AAA pattern.
    [Fact]
    public void HasSeat_KhoaConCho_TraTrue()
    {
        // Arrange
        const int capacity = 30;
        const int active = 10;

        // Act
        var result = RegistrationRules.HasSeat(capacity, active);

        // Assert
        Assert.True(result);
    }

    // TODO(bt03-3.1): write at least 6 more cases, using both [Fact] and [Theory] + [InlineData]:
    //   - HasSeat at the boundaries (capacity - 1, capacity, more than capacity)
    //   - CanChangeStatus: allowed and forbidden transitions (a cancelled registration cannot change)
    //   - IsValidTargetStatus: valid values, wrong case, empty string, null
    //   Name tests as Method_Situation_Result, e.g. HasSeat_KhoaDaDay_TraFalse.
    [Fact]
    public void TODO_Viet_Them_Unit_Test()
    {
        Assert.Fail("TODO(bt03-3.1): replace this placeholder with real unit tests.");
    }
}
