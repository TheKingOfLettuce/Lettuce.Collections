namespace Lettuce.Collections.Tests;

public class ProbabilityTableTests {
    /// <summary>
    /// "a" covers rolls [0, 1), "b" covers rolls [1, 3]
    /// </summary>
    private static ProbabilityTable<string> CreateTable() {
        ProbabilityTable<string> table = new ProbabilityTable<string>();
        table.AddItem("a", 1);
        table.AddItem("b", 2);
        return table;
    }

    [Fact]
    public void NewTable_HasZeroTotalWeight() {
        Assert.Equal(0f, new ProbabilityTable<string>().TotalWeight);
    }

    [Fact]
    public void AddItem_IncreasesTotalWeight() {
        Assert.Equal(3f, CreateTable().TotalWeight);
    }

    [Fact]
    public void AddItem_Duplicate_ThrowsAndLeavesTableUnchanged() {
        ProbabilityTable<string> table = CreateTable();

        Assert.Throws<ArgumentException>(() => table.AddItem("a", 5));
        Assert.Equal(3f, table.TotalWeight);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NegativeInfinity)]
    public void AddItem_InvalidWeight_ThrowsAndLeavesTableUnchanged(float weight) {
        ProbabilityTable<string> table = CreateTable();

        Assert.Throws<ArgumentOutOfRangeException>(() => table.AddItem("c", weight));
        Assert.Equal(3f, table.TotalWeight);
        Assert.False(table.RemoveItem("c"));
    }

    [Fact]
    public void RemoveItem_RemovesItemAndItsWeight() {
        ProbabilityTable<string> table = CreateTable();

        Assert.True(table.RemoveItem("a"));
        Assert.Equal(2f, table.TotalWeight);
        Assert.Equal("b", table.GetRandomItem(0f));
    }

    [Fact]
    public void RemoveItem_Missing_ReturnsFalse() {
        ProbabilityTable<string> table = CreateTable();

        Assert.False(table.RemoveItem("c"));
        Assert.Equal(3f, table.TotalWeight);
    }

    [Fact]
    public void RemoveItem_LargeWeight_LeavesNoRoundingError() {
        ProbabilityTable<string> table = new ProbabilityTable<string>();
        table.AddItem("big", 1e8f);
        table.AddItem("small", 1);

        table.RemoveItem("big");

        Assert.Equal(1f, table.TotalWeight);
    }

    [Fact]
    public void UpdateItem_Raised_ChangesTotalAndSelection() {
        ProbabilityTable<string> table = CreateTable();
        Assert.Equal("b", table.GetRandomItem(1.5f));

        table.UpdateItem("a", 100);

        Assert.Equal(102f, table.TotalWeight);
        Assert.Equal("a", table.GetRandomItem(1.5f));
        Assert.Equal("a", table.GetRandomItem(99f));
        Assert.Equal("b", table.GetRandomItem(100f));
    }

    [Fact]
    public void UpdateItem_Lowered_ChangesTotalAndSelection() {
        ProbabilityTable<string> table = CreateTable();
        Assert.Equal("a", table.GetRandomItem(0.75f));

        table.UpdateItem("a", 0.5f);

        Assert.Equal(2.5f, table.TotalWeight);
        Assert.Equal("b", table.GetRandomItem(0.75f));
    }

    [Fact]
    public void UpdateItem_LargeWeight_LeavesNoRoundingError() {
        ProbabilityTable<string> table = new ProbabilityTable<string>();
        table.AddItem("big", 1e8f);
        table.AddItem("small", 1);

        table.UpdateItem("big", 1);

        Assert.Equal(2f, table.TotalWeight);
    }

    [Fact]
    public void UpdateItem_ThenRemove_LeavesRemainingWeight() {
        ProbabilityTable<string> table = CreateTable();

        table.UpdateItem("b", 100);
        table.RemoveItem("b");

        Assert.Equal(1f, table.TotalWeight);
    }

    [Fact]
    public void UpdateItem_Missing_Throws() {
        ProbabilityTable<string> table = CreateTable();

        Assert.Throws<ArgumentException>(() => table.UpdateItem("c", 1));
        Assert.Equal(3f, table.TotalWeight);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NegativeInfinity)]
    public void UpdateItem_InvalidWeight_ThrowsAndLeavesTableUnchanged(float weight) {
        ProbabilityTable<string> table = CreateTable();

        Assert.Throws<ArgumentOutOfRangeException>(() => table.UpdateItem("a", weight));
        Assert.Equal(3f, table.TotalWeight);
        Assert.Equal("a", table.GetRandomItem(0.5f));
        Assert.Equal("b", table.GetRandomItem(1f));
    }

    [Theory]
    [InlineData(0f, "a")]
    [InlineData(0.99f, "a")]
    [InlineData(1f, "b")]
    [InlineData(2.99f, "b")]
    [InlineData(3f, "b")] // exactly the total weight gives the last item
    public void GetRandomItem_WithRoll_ReturnsItemAtThatWeight(float roll, string expected) {
        Assert.Equal(expected, CreateTable().GetRandomItem(roll));
    }

    [Theory]
    [InlineData(-0.01f)]
    [InlineData(3.01f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NegativeInfinity)]
    public void GetRandomItem_InvalidRoll_Throws(float roll) {
        ProbabilityTable<string> table = CreateTable();

        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetRandomItem(roll));
    }

    [Fact]
    public void GetRandomItem_EmptyTable_Throws() {
        ProbabilityTable<string> table = new ProbabilityTable<string>();

        Assert.Throws<InvalidOperationException>(() => table.GetRandomItem());
        Assert.Throws<InvalidOperationException>(() => table.GetRandomItem(0f));
    }

    /// <summary>
    /// Subtracting weights one by one rounds differently than summing them, so the highest rolls can run past the last item
    /// </summary>
    [Fact]
    public void GetRandomItem_HighestRoll_NeverThrowsFromRounding() {
        Random random = new Random(1);
        for (int i = 0; i < 1000; i++) {
            ProbabilityTable<int> table = new ProbabilityTable<int>();
            for (int item = 0; item < 20; item++) {
                table.AddItem(item, random.NextSingle() + 0.001f);
            }

            float roll = MathF.BitDecrement(1f) * table.TotalWeight;
            Assert.Equal(19, table.GetRandomItem(roll));
        }
    }

    [Fact]
    public void GetRandomItem_NoRoll_FollowsWeights() {
        const int picks = 100_000;
        ProbabilityTable<string> table = new ProbabilityTable<string>();
        table.AddItem("common", 3);
        table.AddItem("rare", 1);

        int common = 0;
        for (int i = 0; i < picks; i++) {
            if (table.GetRandomItem() == "common") {
                common++;
            }
        }

        // expected 0.75, the range is over 14 standard deviations wide each way so this will not fail by chance
        Assert.InRange(common / (double)picks, 0.73, 0.77);
    }
}
