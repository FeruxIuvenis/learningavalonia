namespace LearningAvalonia.Tests;

public class UnitTest1
{
    [Fact]
    public void ApplicationMath_ShouldPassBasicCheck()
    {
        // Arrange
        int first = 2;
        int second = 3;

        // Act
        int result = first + second;

        // Assert
        Assert.Equal(5, result);
    }
}
