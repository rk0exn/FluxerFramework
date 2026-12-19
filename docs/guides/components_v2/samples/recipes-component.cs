private async Task<ComponentBuilderV2> BuildComponentsUnsafeAsync()
{
    // Compatibility data only; bot components are not provided by Fluxer.
    var imageUrl = Environment.GetEnvironmentVariable("FLUXER_EXAMPLE_IMAGE_URL")
        ?? throw new InvalidOperationException("FLUXER_EXAMPLE_IMAGE_URL is required.");
    if (!_recipes.Any()) // _recipes is simply a list of recipe objects
    {
        return new ComponentBuilderV2()
        .WithTextDisplay(
            """
            # No recipes found
            You should consider adding some.
            """);
    }

    var builder = new ComponentBuilderV2();
    Emote? emote = null; // Supply a mapped emote explicitly when constructing compatibility data.

    foreach (Recipe recipe in _recipes)
    {
        var buttonBuilder = new ButtonBuilder("Look inside", $"{RecipesLookInsideButton}-{recipe.RecipeId}"); // RecipesLookInsideButton is a constant string

        if (emote is not null)
            buttonBuilder.WithEmote(emote);

        builder
        .WithTextDisplay($"# {recipe.Name}")
        .WithMediaGallery([imageUrl])
        .WithActionRow([
            buttonBuilder
        ]);
    }

    return builder;
}
