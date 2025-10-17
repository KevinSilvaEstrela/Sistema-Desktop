using System;
using System.Buffers;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Xunit;
using NSubstitute;

namespace Jazz.Commom.ClientProperties.Tests
{
    [Trait("teste de unidade", "BirthDate")]
    public class BirthDateTests
    {
        private interface IUsaBirthDate
        {
            string Format(BirthDate b);
        }

        [Fact(DisplayName = "Deve criar BirthDate via From com o valor igual ao informado")]
        [Trait("teste de unidade", "BirthDate")]
        public void From_DeveRetornarInstanciaComMesmoValor()
        {
            // Arrange
            var data = new DateTime(1990, 5, 10);

            // Act
            var birthDate = BirthDate.From(data);

            // Assert
            Assert.NotNull(birthDate);
            Assert.Equal(data, birthDate.Value);
        }

        [Fact(DisplayName = "Deve converter implicitamente de DateTime para BirthDate mantendo o valor")]
        [Trait("teste de unidade", "BirthDate")]
        public void ImplicitFromDateTime_DeveRetornarInstanciaComMesmoValor()
        {
            // Arrange
            var data = new DateTime(1985, 12, 25);

            // Act
            BirthDate birthDate = data; // operador implícito DateTime -> BirthDate

            // Assert
            Assert.Equal(data, birthDate.Value);
        }

        [Fact(DisplayName = "ToString deve retornar o mesmo resultado de Value.ToString()")]
        [Trait("teste de unidade", "BirthDate")]
        public void ToString_DeveDelegarParaValueToString()
        {
            // Arrange
            var data = new DateTime(2000, 1, 1, 13, 45, 0);
            var birthDate = BirthDate.From(data);

            // Act
            var texto = birthDate.ToString();

            // Assert
            Assert.Equal(birthDate.Value.ToString(), texto);
        }

        [Fact(DisplayName = "Validator deve invalidar idade menor que 18 anos")]
        [Trait("teste de unidade", "BirthDate")]
        public void Validator_DeveInvalidarMenorDe18()
        {
            // Arrange
            var hoje = DateTime.Today;
            var data = hoje.AddYears(-18).AddDays(1); // ainda não fez 18
            var birthDate = BirthDate.From(data);
            var validator = BirthDate.GetValidator();

            // Act
            var resultado = validator.Validate(birthDate);

            // Assert
            Assert.False(resultado.IsValid);
        }

        [Fact(DisplayName = "Validator deve validar idade exatamente 18 anos")]
        [Trait("teste de unidade", "BirthDate")]
        public void Validator_DeveValidarExatamente18()
        {
            // Arrange
            var hoje = DateTime.Today;
            var data = hoje.AddYears(-18); // faz 18 hoje
            var birthDate = BirthDate.From(data);
            var validator = BirthDate.GetValidator();

            // Act
            var resultado = validator.Validate(birthDate);

            // Assert
            Assert.True(resultado.IsValid);
        }

        [Fact(DisplayName = "Validator deve validar idade exatamente 64 anos")]
        [Trait("teste de unidade", "BirthDate")]
        public void Validator_DeveValidarExatamente64()
        {
            // Arrange
            var hoje = DateTime.Today;
            var data = hoje.AddYears(-64); // faz 64 hoje
            var birthDate = BirthDate.From(data);
            var validator = BirthDate.GetValidator();

            // Act
            var resultado = validator.Validate(birthDate);

            // Assert
            Assert.True(resultado.IsValid);
        }

        [Fact(DisplayName = "Validator deve invalidar idade maior que 64 anos")]
        [Trait("teste de unidade", "BirthDate")]
        public void Validator_DeveInvalidarMaiorQue64()
        {
            // Arrange
            var hoje = DateTime.Today;
            var data = hoje.AddYears(-65); // 65 anos
            var birthDate = BirthDate.From(data);
            var validator = BirthDate.GetValidator();

            // Act
            var resultado = validator.Validate(birthDate);

            // Assert
            Assert.False(resultado.IsValid);
        }

        [Fact(DisplayName = "Validator deve invalidar valor padrão (sem data definida)")]
        [Trait("teste de unidade", "BirthDate")]
        public void Validator_DeveInvalidarValorPadrao()
        {
            // Arrange
            var birthDate = new BirthDate(); // Value padrão (DateTime.MinValue)
            var validator = BirthDate.GetValidator();

            // Act
            var resultado = validator.Validate(birthDate);

            // Assert
            Assert.False(resultado.IsValid);
        }

        [Fact(DisplayName = "JsonConverter.Write deve serializar no formato yyyy-MM-dd")]
        [Trait("teste de unidade", "BirthDate")]
        public void JsonConverter_Write_DeveSerializarFormatoEsperado()
        {
            // Arrange
            var data = new DateTime(2020, 7, 23);
            var birthDate = BirthDate.From(data);
            var converter = new BirthDate.BirthDateJsonConverter();

            var buffer = new ArrayBufferWriter<byte>();
            using var writer = new Utf8JsonWriter(buffer);

            // Act
            converter.Write(writer, birthDate, new JsonSerializerOptions());
            writer.Flush();
            var json = Encoding.UTF8.GetString(buffer.WrittenSpan);

            // Assert
            Assert.Equal("\"2020-07-23\"", json);
        }

        [Fact(DisplayName = "JsonConverter.Read deve desserializar data válida e normalizar para Date (sem horário)")]
        [Trait("teste de unidade", "BirthDate")]
        public void JsonConverter_Read_DeveDesserializarDataValida()
        {
            // Arrange
            var json = "\"2001-02-03T10:20:30Z\"";
            var utf8 = Encoding.UTF8.GetBytes(json);
            var reader = new Utf8JsonReader(utf8);
            reader.Read(); // posiciona no primeiro token
            var converter = new BirthDate.BirthDateJsonConverter();

            // Act
            var result = converter.Read(ref reader, typeof(BirthDate), new JsonSerializerOptions());

            // Assert
            Assert.NotNull(result);
            Assert.Equal(new DateTime(2001, 2, 3), result!.Value);
        }

        [Fact(DisplayName = "JsonConverter.Read deve retornar null para string vazia \"\"")]
        [Trait("teste de unidade", "BirthDate")]
        public void JsonConverter_Read_DeveRetornarNullParaStringVazia()
        {
            // Arrange
            var json = "\"\""; // string vazia
            var utf8 = Encoding.UTF8.GetBytes(json);
            var reader = new Utf8JsonReader(utf8);
            reader.Read();
            var converter = new BirthDate.BirthDateJsonConverter();

            // Act
            var result = converter.Read(ref reader, typeof(BirthDate), new JsonSerializerOptions());

            // Assert
            Assert.Null(result);
        }

        [Fact(DisplayName = "JsonConverter.Read deve retornar null para valor inválido")]
        [Trait("teste de unidade", "BirthDate")]
        public void JsonConverter_Read_DeveRetornarNullParaValorInvalido()
        {
            // Arrange
            var json = "\"nao-e-uma-data\"";
            var utf8 = Encoding.UTF8.GetBytes(json);
            var reader = new Utf8JsonReader(utf8);
            reader.Read();
            var converter = new BirthDate.BirthDateJsonConverter();

            // Act
            var result = converter.Read(ref reader, typeof(BirthDate), new JsonSerializerOptions());

            // Assert
            Assert.Null(result);
        }

        [Fact(DisplayName = "JsonConverter.Read deve retornar null para token null")]
        [Trait("teste de unidade", "BirthDate")]
        public void JsonConverter_Read_DeveRetornarNullParaTokenNull()
        {
            // Arrange
            var json = "null";
            var utf8 = Encoding.UTF8.GetBytes(json);
            var reader = new Utf8JsonReader(utf8);
            reader.Read();
            var converter = new BirthDate.BirthDateJsonConverter();

            // Act
            var result = converter.Read(ref reader, typeof(BirthDate), new JsonSerializerOptions());

            // Assert
            Assert.Null(result);
        }

        [Fact(DisplayName = "JsonSerializer deve usar o converter e serializar como string yyyy-MM-dd")]
        [Trait("teste de unidade", "BirthDate")]
        public void JsonSerializer_DeveUtilizarConverterEmSerializacao()
        {
            // Arrange
            var b = BirthDate.From(new DateTime(2012, 6, 30));

            // Act
            var json = JsonSerializer.Serialize(b);

            // Assert
            Assert.Equal("\"2012-06-30\"", json);
        }

        [Fact(DisplayName = "JsonSerializer deve usar o converter e desserializar corretamente")]
        [Trait("teste de unidade", "BirthDate")]
        public void JsonSerializer_DeveUtilizarConverterEmDesserializacao()
        {
            // Arrange
            var json = "\"1999-11-21\"";

            // Act
            var b = JsonSerializer.Deserialize<BirthDate>(json);

            // Assert
            Assert.NotNull(b);
            Assert.Equal(new DateTime(1999, 11, 21), b!.Value);
        }

        [Fact(DisplayName = "From não deve lançar exceção para data inválida (apenas marca validação como inválida)")]
        [Trait("teste de unidade", "BirthDate")]
        public void From_NaoLancaParaDataInvalida()
        {
            // Arrange
            var hoje = DateTime.Today;
            var dataInvalida = hoje.AddYears(-10); // menor de idade

            // Act
            var ex = Record.Exception(() => BirthDate.From(dataInvalida));

            // Assert
            Assert.Null(ex);
        }

        [Fact(DisplayName = "Exemplo NSubstitute: Consumidor recebe BirthDate e retorna ToString() da instância")]
        [Trait("teste de unidade", "BirthDate")]
        public void NSubstitute_Consumidor_InterageComBirthDate()
        {
            // Arrange
            var birthDate = BirthDate.From(new DateTime(2002, 4, 5));
            var consumidor = Substitute.For<IUsaBirthDate>();
            consumidor.Format(Arg.Any<BirthDate>())
                .Returns(ci => ci.Arg<BirthDate>().ToString());

            // Act
            var resultado = consumidor.Format(birthDate);

            // Assert
            Assert.Equal(birthDate.ToString(), resultado);
            consumidor.Received(1).Format(birthDate);
        }
    }
}
