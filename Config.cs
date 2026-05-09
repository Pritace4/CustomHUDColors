using Nautilus.Json;
using Nautilus.Options.Attributes;

public class ModConfig : ConfigFile
{
    [Toggle("Enable Custom Colors")]
    public bool EnableCustomColors = true;

    [Slider("Health Bar Red", 0f, 255f, Step = 1f, Format = "{0:0}")] public float HealthR = 255f;
    [Slider("Health Bar Green", 0f, 255f, Step = 1f, Format = "{0:0}")] public float HealthG = 0f;
    [Slider("Health Bar Blue", 0f, 255f, Step = 1f, Format = "{0:0}")] public float HealthB = 0f;
    [Slider("Health Bar Transparency", 0f, 255f, Step = 1f, Format = "{0:0}")] public float HealthA = 255f;

    [Slider("Health Icon Red", 0f, 255f, Step = 1f, Format = "{0:0}")] public float HealthIconR = 255f;
    [Slider("Health Icon Green", 0f, 255f, Step = 1f, Format = "{0:0}")] public float HealthIconG = 255f;
    [Slider("Health Icon Blue", 0f, 255f, Step = 1f, Format = "{0:0}")] public float HealthIconB = 255f;
    [Slider("Health Icon Transparency", 0f, 255f, Step = 1f, Format = "{0:0}")] public float HealthIconA = 255f;

    [Slider("Oxygen Bar Red", 0f, 255f, Step = 1f, Format = "{0:0}")] public float OxygenR = 0f;
    [Slider("Oxygen Bar Green", 0f, 255f, Step = 1f, Format = "{0:0}")] public float OxygenG = 255f;
    [Slider("Oxygen Bar Blue", 0f, 255f, Step = 1f, Format = "{0:0}")] public float OxygenB = 255f;
    [Slider("Oxygen Bar Transparency", 0f, 255f, Step = 1f, Format = "{0:0}")] public float OxygenA = 255f;

    [Slider("Food Bar Red", 0f, 255f, Step = 1f, Format = "{0:0}")] public float FoodR = 100f;
    [Slider("Food Bar Green", 0f, 255f, Step = 1f, Format = "{0:0}")] public float FoodG = 255f;
    [Slider("Food Bar Blue", 0f, 255f, Step = 1f, Format = "{0:0}")] public float FoodB = 0f;
    [Slider("Food Bar Transparency", 0f, 255f, Step = 1f, Format = "{0:0}")] public float FoodA = 255f;

    [Slider("Food Icon Red", 0f, 255f, Step = 1f, Format = "{0:0}")] public float FoodIconR = 255f;
    [Slider("Food Icon Green", 0f, 255f, Step = 1f, Format = "{0:0}")] public float FoodIconG = 255f;
    [Slider("Food Icon Blue", 0f, 255f, Step = 1f, Format = "{0:0}")] public float FoodIconB = 255f;
    [Slider("Food Icon Transparency", 0f, 255f, Step = 1f, Format = "{0:0}")] public float FoodIconA = 255f;

    [Slider("Water Bar Red", 0f, 255f, Step = 1f, Format = "{0:0}")] public float WaterR = 0f;
    [Slider("Water Bar Green", 0f, 255f, Step = 1f, Format = "{0:0}")] public float WaterG = 150f;
    [Slider("Water Bar Blue", 0f, 255f, Step = 1f, Format = "{0:0}")] public float WaterB = 255f;
    [Slider("Water Bar Transparency", 0f, 255f, Step = 1f, Format = "{0:0}")] public float WaterA = 255f;

    [Slider("Water Icon Red", 0f, 255f, Step = 1f, Format = "{0:0}")] public float WaterIconR = 255f;
    [Slider("Water Icon Green", 0f, 255f, Step = 1f, Format = "{0:0}")] public float WaterIconG = 255f;
    [Slider("Water Icon Blue", 0f, 255f, Step = 1f, Format = "{0:0}")] public float WaterIconB = 255f;
    [Slider("Water Icon Transparency", 0f, 255f, Step = 1f, Format = "{0:0}")] public float WaterIconA = 255f;
}