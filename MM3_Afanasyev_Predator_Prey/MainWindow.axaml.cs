using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Avalonia;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MM3_Afanasyev_Predator_Prey
{
    public partial class MainWindow : Window
    {
        private readonly LotkaVolterraParameters _baseParameters;
        private List<(double X0, double Y0, string Name)> _initialConditions;
        private List<SimulationResult> _simulationResults = new List<SimulationResult>();
        private CartesianChart _timeChart;
        private CartesianChart _phaseChart;

        public MainWindow()
        {
            _baseParameters = new LotkaVolterraParameters
            {
                Epsilon = 0.72,
                Beta = 0.15,
                Alpha = 0.0125,
                Delta = 0.009,
                Generations = 150
            };
            _initialConditions = new List<(double, double, string)>
            {
                (700, 200, "Высокая популяция хищников"),
                (700, 150, "Средняя популяция хищников"),
                (700, 100, "Низкая популяция хищников")
            };
            InitializeComponent();
            RunSimulations();
            SetupCharts();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
            _timeChart = this.FindControl<CartesianChart>("TimeChart");
            _phaseChart = this.FindControl<CartesianChart>("PhaseChart");
        }
        private void RunSimulations()
        {
            _simulationResults.Clear();
            foreach (var (x0, y0, name) in _initialConditions)
            {
                var parameters = new LotkaVolterraParameters
                {
                    Epsilon = _baseParameters.Epsilon,
                    Beta = _baseParameters.Beta,
                    Alpha = _baseParameters.Alpha,
                    Delta = _baseParameters.Delta,
                    X0 = x0,
                    Y0 = y0,
                    Generations = _baseParameters.Generations
                };
                var result = LotkaVolterraSimulator.Simulate(parameters);
                _simulationResults.Add(result);
            }
        }
        private void SetupCharts()
        {
            _timeChart.DrawMargin = new LiveChartsCore.Measure.Margin(20);
            _phaseChart.DrawMargin = new LiveChartsCore.Measure.Margin(20);
            var timeSeries = new List<ISeries>();
            for (int i = 0; i < _simulationResults.Count; i++)
            {
                var result = _simulationResults[i];

                timeSeries.Add(new LineSeries<double>
                {
                    Values = result.Prey,
                    Name = $"Жертвы ({_initialConditions[i].Name})",
                    Stroke = new SolidColorPaint(GetColorForSeries(i), 2),
                    GeometryStroke = new SolidColorPaint(GetColorForSeries(i), 2),
                    GeometrySize = 0
                });

                timeSeries.Add(new LineSeries<double>
                {
                    Values = result.Predators,
                    Name = $"Хищники ({_initialConditions[i].Name})",
                    Stroke = new SolidColorPaint(GetColorForSeries(i), 2),
                    GeometryStroke = new SolidColorPaint(GetColorForSeries(i), 2),
                    GeometrySize = 0,
                    LineSmoothness = 0
                });
            }
            _timeChart.Series = timeSeries;
            _timeChart.XAxes = new List<Axis>
            {
                new Axis { Name = "Поколение", NameTextSize = 14 }
            };
            _timeChart.YAxes = new List<Axis>
            {
                new Axis { Name = "Численность", NameTextSize = 14 }
            };
            var phaseSeries = new List<ISeries>();

            for (int i = 0; i < _simulationResults.Count; i++)
            {
                var result = _simulationResults[i];

                phaseSeries.Add(new LineSeries<ObservablePoint>
                {
                    Values = result.Prey.Select((x, idx) => new ObservablePoint(x, result.Predators[idx])).ToList(),
                    Name = _initialConditions[i].Name,
                    Stroke = new SolidColorPaint(GetColorForSeries(i), 2),
                    GeometryStroke = new SolidColorPaint(GetColorForSeries(i), 2),
                    GeometrySize = 0,
                    LineSmoothness = 0
                });
            }
            var stationaryPoint = new ScatterSeries<ObservablePoint>
            {
                Values = new List<ObservablePoint> {
                    new ObservablePoint(_baseParameters.XStationary, _baseParameters.YStationary)
                },
                Name = "Стационарная точка",
                Fill = new SolidColorPaint(SKColors.Black),
                Stroke = new SolidColorPaint(SKColors.Black),
                GeometrySize = 10
            };
            phaseSeries.Add(stationaryPoint);
            _phaseChart.Series = phaseSeries;
            _phaseChart.XAxes = new List<Axis>
            {
                new Axis { Name = "Численность жертв", NameTextSize = 14 }
            };
            _phaseChart.YAxes = new List<Axis>
            {
                new Axis { Name = "Численность хищников", NameTextSize = 14 }
            };
        }
        private SKColor GetColorForSeries(int index)
        {
            var colors = new[]
            {
                new SKColor(0, 0, 255),
                new SKColor(255, 0, 0),
                new SKColor(0, 128, 0)
            };
            return colors[index % colors.Length];
        }
    }
}