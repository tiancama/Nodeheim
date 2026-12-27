namespace Nodeheim.Persistence;

// The registered form of an ISectionMapper<TModel>. The descriptive properties are read once at registration, so that
// the checks of the registration remain valid.
internal sealed class RegisteredSectionMapper<TModel> : IRegisteredSectionMapper
    where TModel : class
{
    private readonly ISectionMapper<TModel> _mapper;

    public RegisteredSectionMapper(ISectionMapper<TModel> mapper)
    {
        _mapper = mapper;
        SectionKey = mapper.SectionKey;
        ContentVersion = mapper.ContentVersion;
    }

    public SectionKey SectionKey { get; }

    public ContentVersion? ContentVersion { get; }

    public object? Read(Section section, SectionIssues issues)
    {
        TModel? model = _mapper.Read(section, issues);

        if (model is null && !issues.HasRejection)
            throw new InvalidOperationException(
                $"Section '{SectionKey.Name}': the mapper returned no model without reporting a rejection.");

        if (model is not null && issues.HasRejection)
            throw new InvalidOperationException(
                $"Section '{SectionKey.Name}': the mapper returned a model after reporting a rejection.");

        return model;
    }

    public IEnumerable<TreeElement> Write(object model)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (model is not TModel typedModel)
            throw new ArgumentException(
                $"Section '{SectionKey.Name}': the model is of type '{model.GetType()}', not '{typeof(TModel)}'.",
                nameof(model));

        return _mapper.Write(typedModel);
    }
}
