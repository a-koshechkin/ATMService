using ATMSimulator.Services;

namespace ATMSimulator
{
    class Program
    {
        const string dataSource = "Banknotes.txt";
        const string dataFolder = "Data";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var banknotesFolderPath = Path.Combine(Directory.GetCurrentDirectory(), dataFolder);
            var banknotesFilePath = Path.Combine(banknotesFolderPath, dataSource);

            if (!File.Exists(banknotesFilePath))
            {
                Console.WriteLine($"❌ Ошибка: файл {dataSource} не найден!\n" +
                    $"Ожидаемое расположение: {banknotesFolderPath}\n" +
                    $"Нажмите на любую клавишу, чтобы выйти...");
                Console.ReadKey();
                return;
            }

            var atmService = new ATMService(new BanknoteService(banknotesFilePath));

            while (true)
            {
                Console.WriteLine("=== Симулятор банкомата ===\n" +
                    "Введите сумму для выдачи (или введите 'выход' чтобы выйти):\n" +
                    "Запрос: ");
                var input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input) || input.Equals("выход", StringComparison.CurrentCultureIgnoreCase))
                {
                    Console.WriteLine("Спасибо, что воспользовались нашим сервисом!");
                    break;
                }

                if (!int.TryParse(input, out int requestedAmount))
                {
                    Console.WriteLine("Некорректный ввод. Введите положительное целое число.\n");
                    continue;
                }

                if (requestedAmount <= 0)
                {
                    Console.WriteLine("Число должно быть положительным.\n");
                    continue;
                }

                Console.WriteLine($"Обработка запроса {requestedAmount}...");

                var result = atmService.WithdrawAmount(requestedAmount);

                if (result.IsSuccess)
                {
                    Console.WriteLine($"✅ {result.Message}\n" +
                        $"Выданы следующие банкноты:");

                    foreach (var banknote in result.IssuedBanknotes)
                    {
                        Console.WriteLine($"  {banknote.Quantity} x {banknote.Denomination} = {banknote.Quantity * banknote.Denomination}");
                    }
                }
                else
                {
                    Console.WriteLine($"❌ {result.Message}");
                }

                Console.WriteLine();
            }
        }
    }
}
