using System;
using System.Collections.Generic;
using System.Linq;

namespace MM3_Afanasyev_Predator_Prey
{
    /// <summary>
    /// Параметры модели "хищник-жертва" Вольтерра-Лотки
    /// </summary>
    public class LotkaVolterraParameters
    {
        /// <summary>
        /// Биотический потенциал популяции жертв (ε)
        /// </summary>
        public double Epsilon { get; set; }

        /// <summary>
        /// Коэффициент естественной смертности хищников (β)
        /// </summary>
        public double Beta { get; set; }

        /// <summary>
        /// Коэффициент гибели жертв из-за встречи с хищником (α)
        /// </summary>
        public double Alpha { get; set; }

        /// <summary>
        /// Коэффициент рождаемости хищников (δ)
        /// </summary>
        public double Delta { get; set; }

        /// <summary>
        /// Начальное количество жертв
        /// </summary>
        public double X0 { get; set; }

        /// <summary>
        /// Начальное количество хищников
        /// </summary>
        public double Y0 { get; set; }

        /// <summary>
        /// Количество поколений для моделирования
        /// </summary>
        public int Generations { get; set; }

        /// <summary>
        /// Стационарное значение численности жертв
        /// </summary>
        public double XStationary => Beta / Delta;

        /// <summary>
        /// Стационарное значение численности хищников
        /// </summary>
        public double YStationary => Epsilon / Alpha;
    }

    /// <summary>
    /// Результаты симуляции
    /// </summary>
    public class SimulationResult
    {
        public List<double> Time { get; } = new List<double>();
        public List<double> Prey { get; } = new List<double>();
        public List<double> Predators { get; } = new List<double>();

        /// <summary>
        /// Определяет, вымерла ли популяция
        /// </summary>
        public bool PopulationExtinct => Prey.LastOrDefault() < 1 || Predators.LastOrDefault() < 1;
    }

    /// <summary>
    /// Модель Вольтерра-Лотки для симуляции
    /// </summary>
    public static class LotkaVolterraSimulator
    {
        /// <summary>
        /// Запускает симуляцию модели "хищник-жертва"
        /// </summary>
        /// <param name="parameters">Параметры модели</param>
        /// <returns>Результаты симуляции</returns>
        public static SimulationResult Simulate(LotkaVolterraParameters parameters)
        {
            var result = new SimulationResult();
            double x = parameters.X0;
            double y = parameters.Y0;
            result.Time.Add(0);
            result.Prey.Add(x);
            result.Predators.Add(y);

            for (int i = 1; i <= parameters.Generations; i++)
            {
                // Формулы из Excel:
                // x_next = (1 + ε - αy) * x
                // y_next = (1 + δx - β) * y
                x = x * (1 + parameters.Epsilon - parameters.Alpha * y);
                y = y * (1 + parameters.Delta * x - parameters.Beta);

                // Проверка на отрицательные значения (популяция не может быть отрицательной)
                if (x < 0) x = 0;
                if (y < 0) y = 0;

                result.Time.Add(i);
                result.Prey.Add(x);
                result.Predators.Add(y);

                // Если популяция вымерла, завершаем симуляцию
                if (x < 1 && y < 1) break;
            }

            return result;
        }
    }
}