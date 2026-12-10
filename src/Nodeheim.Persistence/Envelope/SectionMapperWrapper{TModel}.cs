using Nodeheim.Persistence.Documents;

namespace Nodeheim.Persistence;

/// <summary>
/// Represents the registered form of an <see cref="ISectionMapper{TModel}"/>.
/// </summary>
/// <remarks>
/// The descriptive properties are read once at registration, so that the checks of the registration remain valid.
/// </remarks>
internal sealed class SectionMapperWrapper<TModel> : ISectionMapper
    where TModel : class
{
    private readonly ISectionMapper<TModel> _mapper;

    public SectionMapperWrapper(ISectionMapper<TModel> mapper)
    {
        _mapper = mapper;
        SectionType = mapper.SectionType;
        ContentVersion = mapper.ContentVersion;
    }

    public SectionType SectionType { get; }

    public ContentVersion ContentVersion { get; }

    public object? Read(DocumentSection? section, SectionIssues issues)
    {
        TModel? model = _mapper.Read(section, issues);

        if (model is null && !issues.HasRejection)
            throw new InvalidOperationException(
                $"Section '{SectionType.Name}': the mapper returned no model without reporting a rejection.");

        if (model is not null && issues.HasRejection)
            throw new InvalidOperationException(
                $"Section '{SectionType.Name}': the mapper returned a model after reporting a rejection.");

        if (model is not null && section is { Content: null })
            throw new InvalidOperationException(
                $"Section '{SectionType.Name}': the mapper returned a model for a section without content.");

        return model;
    }

    public TreeElement Write(object model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (model is not TModel typedModel)
            throw new ArgumentException(
                $"Section '{SectionType.Name}': the model is of type '{model.GetType()}', not '{typeof(TModel)}'.",
                nameof(model));

        return _mapper.Write(typedModel);
    }
}
