using helpers;
using LibraryService.Features;
using LibraryService.Providers;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryService;

public static class LibraryServiceExtension
{
    public static IServiceCollection AddLibraryService(this IServiceCollection services)
    {
        services
            .AddSingleton<IDataProvider, DataProvider>()
            .AddSingleton<BaseServiceFeature, GetAllBooks>()
            .AddSingleton<BaseServiceFeature, GetBookById>()
            .AddSingleton<BaseServiceFeature, AddBook>()
            .AddSingleton<BaseServiceFeature, UpdateBook>()
            .AddSingleton<BaseServiceFeature, DeleteBook>()
            .AddSingleton<BaseServiceFeature, GetAllMembers>()
            .AddSingleton<BaseServiceFeature, GetMemberById>()
            .AddSingleton<BaseServiceFeature, AddMember>()
            .AddSingleton<BaseServiceFeature, UpdateMember>()
            .AddSingleton<BaseServiceFeature, DeleteMember>()
            .AddSingleton<BaseServiceFeature, AddBorrowRecord>()
            .AddSingleton<BaseServiceFeature, UpdateBorrowRecord>()
            .AddSingleton<BaseServiceFeature, GetAllBorrowRecords>()
            .AddSingleton<BaseServiceFeature, GetBorrowRecordById>()
            .AddSingleton<BaseServiceFeature, AddAuthor>()
            .AddSingleton<BaseServiceFeature, UpdateAuthor>()
            .AddSingleton<BaseServiceFeature, GetAllAuthors>()
            .AddSingleton<BaseServiceFeature, GetAuthorById>()
            .AddSingleton<BaseServiceFeature, DeleteAuthor>()
            .AddSingleton<BaseServiceFeature, AddPublisher>()
            .AddSingleton<BaseServiceFeature, GetAllPublishers>()
            .AddSingleton<BaseServiceFeature, GetPublisherById>()
            .AddSingleton<BaseServiceFeature, UpdatePublisher>()
            .AddSingleton<BaseServiceFeature, DeletePublisher>()
            ;

        return services;
    }
}