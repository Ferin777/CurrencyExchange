using CurrencyExchange.Client.Forms;
using CurrencyExchange.Client.Networking;
using CurrencyExchange.Shared.DTOs;

namespace CurrencyExchange.Client;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // ApiClient живёт весь процесс и переиспользуется между сессиями.
        // Владеет им только Program — формы его не диспозят.
        using var api = new ApiClient();

        while (true)
        {
            SessionDto session;
            using (var login = new LoginForm(api))
            {
                if (login.ShowDialog() != DialogResult.OK || login.Session is null)
                    return; // пользователь закрыл форму входа — выходим

                session = login.Session;
            }

            using var main = new MainForm(api, session);
            Application.Run(main);

            // Нажали X — выходим. Нажали «Выйти» — возвращаемся на форму входа.
            if (!main.LogoutRequested)
                return;
        }
    }
}
