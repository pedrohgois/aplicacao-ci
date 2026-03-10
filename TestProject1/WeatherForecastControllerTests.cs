using Microsoft.Extensions.Logging;
using WebApplication1.Controllers;
using Xunit;

namespace WebApplication1.UnitTests.Controllers
{
    public class WeatherForecastControllerTests
    {
        private readonly WeatherForecastController _controller;

        public WeatherForecastControllerTests()
        {
            ILogger<WeatherForecastController> logger = new LoggerFactory()
                .CreateLogger<WeatherForecastController>();

            _controller = new WeatherForecastController(logger);
        }

        [Fact(DisplayName = "Get deve retornar 5 previsões")]
        public void Get_DeveRetornarCincoPrevisoes()
        {
            // Act
            IEnumerable<WeatherForecast> result = _controller.Get();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(5, result.Count());
        }

        [Fact(DisplayName = "Get deve retornar temperaturas dentro do intervalo esperado")]
        public void Get_DeveRetornarTemperaturasDentroDoIntervaloEsperado()
        {
            // Act
            IEnumerable<WeatherForecast> result = _controller.Get();

            // Assert
            foreach (WeatherForecast item in result)
            {
                Assert.InRange(item.TemperatureC, -20, 54);
            }
        }

        [Fact(DisplayName = "Get deve retornar summaries válidos")]
        public void Get_DeveRetornarSummariesValidos()
        {
            // Arrange
            string[] summariesValidos =
            {
                "Freezing", "Bracing", "Chilly", "Cool", "Mild",
                "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
            };

            // Act
            IEnumerable<WeatherForecast> result = _controller.Get();

            // Assert
            foreach (WeatherForecast item in result)
            {
                Assert.Contains(item.Summary, summariesValidos);
            }
        }

        [Fact(DisplayName = "Get deve retornar datas futuras sequenciais de 1 a 5 dias")]
        public void Get_DeveRetornarDatasFuturasSequenciais()
        {
            // Arrange
            DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);

            // Act
            WeatherForecast[] result = _controller.Get().ToArray();

            // Assert
            Assert.Equal(5, result.Length);
            Assert.Equal(hoje.AddDays(1), result[0].Date);
            Assert.Equal(hoje.AddDays(2), result[1].Date);
            Assert.Equal(hoje.AddDays(3), result[2].Date);
            Assert.Equal(hoje.AddDays(4), result[3].Date);
            Assert.Equal(hoje.AddDays(5), result[4].Date);
        }

        [Fact(DisplayName = "Get deve retornar itens preenchidos")]
        public void Get_DeveRetornarItensPreenchidos()
        {
            // Act
            IEnumerable<WeatherForecast> result = _controller.Get();

            // Assert
            foreach (WeatherForecast item in result)
            {
                Assert.NotEqual(default, item.Date);
                Assert.False(string.IsNullOrWhiteSpace(item.Summary));
            }
        }
    }
}