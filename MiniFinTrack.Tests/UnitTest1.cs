namespace MiniFinTrack.Tests;

public class UnitTest1
{
    [Fact]
    public void Addition_ShouldReturnCorrectSum()
    {
        int a  = 7;
        int b = 4;
        int result = a + b;
        Assert.Equal(11,result);
    }
}
