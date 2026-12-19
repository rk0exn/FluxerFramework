private static ComponentBuilderV2 BuildComponentUnsafe(Recipe recipe, Units units = Units.Si)
{
    // Compatibility data only; bot components are not provided by Fluxer.
    var imageUrl = Environment.GetEnvironmentVariable("FLUXER_EXAMPLE_IMAGE_URL")
        ?? throw new InvalidOperationException("FLUXER_EXAMPLE_IMAGE_URL is required.");
    StringBuilder ingredients = new($"## Ingredients{Environment.NewLine}");
    StringBuilder instructions = new($"## Instructions{Environment.NewLine}");
    ButtonBuilder servingsModalButton = new ButtonBuilder()
    .WithCustomId(RecipeServingsModal)
    .WithLabel("Set servings")
    .WithStyle(ButtonStyle.Primary);

    foreach (RecipeIngredient recipeIngredient in recipe.RecipeIngredients)
    {
        ingredients.Append($"`{recipeIngredient.Quantity} {recipeIngredient.Unit.ToSymbol()}` {recipeIngredient.Ingredient.Name} ");

        if (recipeIngredient.Optional)
            ingredients.AppendLine("[Optional]");
        else
            ingredients.Append(Environment.NewLine);
    }

    for (var i = 0; i < recipe.Instruction.Length; i++)
        instructions.AppendLine($"`{i + 1}.` {recipe.Instruction[i]}{Environment.NewLine}");

    return new ComponentBuilderV2()
    .WithTextDisplay($"# {recipe.Name}", RecipeNameDisplay)
    .WithTextDisplay($"-# {recipe.Servings} servings", RecipeServingsDisplay)
    .WithMediaGallery([
        imageUrl
    ])
    .WithActionRow([servingsModalButton])
    .WithTextDisplay(ingredients.ToString())
    .WithTextDisplay($"""
    ## Oven Settings
    Mode: `{recipe.OvenMode.ToHumanReadable()}`
    Temperature: `{recipe.Temperature.Convert(Unit.Temperature, Units.Si, units)} {units.ToSymbol()}`
    """)
    .WithActionRow([
        new SelectMenuBuilder(
            RecipeUnitInput,
            options:[
                new SelectMenuOptionBuilder(
                    "Metric",
                    "1",
                    isDefault: units == Units.Metric),
                    new SelectMenuOptionBuilder(
                        "Imperial",
                        "2",
                        isDefault: units == Units.Imperial),
                        new SelectMenuOptionBuilder(
                            "Kelvin",
                            "0",
                            isDefault: units == Units.Si)
            ],
            id: RecipeUnitSelectMenu
        )
    ])
    .WithTextDisplay(instructions.ToString());
}
