using Microsoft.Extensions.Logging;
using Kutuphanem.Services;
using Kutuphanem.ViewModels;
using Kutuphanem.Views;

namespace Kutuphanem;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif
        string databasePath = Path.Combine(FileSystem.AppDataDirectory, "books.db3");

        builder.Services.AddSingleton<IBookRepository>(
            _ => new SqliteBookRepository(databasePath));
        builder.Services.AddSingleton<BooksViewModel>();
        builder.Services.AddSingleton<EditPage>();
        builder.Services.AddSingleton<LibraryPage>();
        builder.Services.AddSingleton<ShelvesViewModel>();
        builder.Services.AddSingleton<ShelvesPage>();

        return builder.Build();
    }
}