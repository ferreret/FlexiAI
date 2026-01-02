using System.Text.Json;
using FlexiAI.Abstractions.Enums;
using FlexiAI.Abstractions.Helpers;
using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Models.Pipeline;
using Xunit;

namespace FlexiAI.Tests;

public class DataModelTests
{
    [Fact]
    public void Batch_Serialization_ShouldWork()
    {
        // Arrange
        var batch = new Batch
        {
            Name = "Lote Test",
            Status = BatchStatus.Pending
        };

        var doc = new Document
        {
            Name = "Doc1.pdf",
            FileExtension = ".pdf",
            Status = DocumentStatus.Pending
        };
        doc.Metadata.Add("Tipo", "Factura");
        
        batch.Documents.Add(doc);
        batch.Metadata.Add("Prioridad", "Alta");

        // Act
        string json = JsonSerializer.Serialize(batch, JsonDefaults.Options);
        var deserialized = JsonSerializer.Deserialize<Batch>(json, JsonDefaults.Options);

        // Assert
        Assert.NotNull(deserialized);
        Assert.Equal(batch.Id, deserialized.Id);
        Assert.Equal(batch.Name, deserialized.Name);
        Assert.Single(deserialized.Documents);
        Assert.Equal("Factura", deserialized.Documents[0].Metadata.GetValue<string>("Tipo"));
        Assert.Equal("Alta", deserialized.Metadata.GetValue<string>("Prioridad"));
    }

    [Fact]
    public void Configuration_Serialization_ShouldWork()
    {
        // Arrange
        var config = new Configuration
        {
            Name = "Pipeline OCR",
            Description = "Lógica de procesamiento OCR"
        };

        config.Steps.Add(new PipelineStep
        {
            Order = 1,
            ModuleId = "BarcodeReader",
            Name = "Leer Código",
            ConfigurationJson = "{\"Types\":[\"QRCode\"]}"
        });

        // Act
        string json = JsonSerializer.Serialize(config, JsonDefaults.Options);
        var deserialized = JsonSerializer.Deserialize<Configuration>(json, JsonDefaults.Options);

        // Assert
        Assert.NotNull(deserialized);
        Assert.Equal(config.Id, deserialized.Id);
        Assert.Single(deserialized.Steps);
        Assert.Equal("BarcodeReader", deserialized.Steps[0].ModuleId);
    }
}
