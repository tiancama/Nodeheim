namespace Nodeheim.Persistence;

// A registered section mapper whose model type is known only at run time. Instances are created by
// SectionMapperRegistry around an ISectionMapper<TModel>.
internal interface IRegisteredSectionMapper
{
    SectionKey SectionKey { get; }

    ContentVersion? ContentVersion { get; }

    // Throws InvalidOperationException if the mapper returned a model after a rejection, or null without a rejection.
    object? Read(Section section, SectionIssues issues);

    // Throws ArgumentException if model is not of the model type of the mapper.
    IEnumerable<TreeElement> Write(object model);
}
