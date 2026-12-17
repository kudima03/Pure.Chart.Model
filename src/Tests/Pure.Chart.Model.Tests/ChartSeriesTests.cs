using Pure.Chart.Model.Abstractions;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;

namespace Pure.Chart.Model.Tests;

public sealed record ChartSeriesTests
{
    [Fact]
    public void InitializeLegendCorrectly()
    {
        IString legend = new RandomString();

        IChartSeries series = new ChartSeries(
            legend,
            new RandomString(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        Assert.Equal(legend.TextValue, series.Legend.TextValue);
    }

    [Fact]
    public void InitializeXAxisSourceCorrectly()
    {
        IString xAxisSource = new RandomString();

        IChartSeries series = new ChartSeries(
            new RandomString(),
            xAxisSource,
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        Assert.Equal(xAxisSource.TextValue, series.XAxisSource.TextValue);
    }

    [Fact]
    public void InitializeYAxisSourceCorrectly()
    {
        IString yAxisSource = new RandomString();

        IChartSeries series = new ChartSeries(
            new RandomString(),
            new RandomString(),
            yAxisSource,
            new RandomString(),
            new RandomString()
        );

        Assert.Equal(yAxisSource.TextValue, series.YAxisSource.TextValue);
    }

    [Fact]
    public void InitializeLineTypeCorrectly()
    {
        IString lineType = new RandomString();

        IChartSeries series = new ChartSeries(
            new RandomString(),
            new RandomString(),
            new RandomString(),
            lineType,
            new RandomString()
        );

        Assert.Equal(lineType.TextValue, series.LineType.TextValue);
    }

    [Fact]
    public void InitializeColorCorrectly()
    {
        IString color = new RandomString();

        IChartSeries series = new ChartSeries(
            new RandomString(),
            new RandomString(),
            new RandomString(),
            new RandomString(),
            color
        );

        Assert.Equal(color.TextValue, series.Color.TextValue);
    }
}
