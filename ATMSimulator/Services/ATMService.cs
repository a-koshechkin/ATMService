using ATMSimulator.Models;

namespace ATMSimulator.Services
{
    public class ATMService(BanknoteService banknoteService)
    {
        private readonly BanknoteService _banknoteService = banknoteService;
        private const long MaxAmount = 1_000_000_000_000;
        private const int MaxDynamicCombinations = 1000;

        public ATMResult WithdrawAmount(long requestedAmount)
        {
            if (requestedAmount <= 0)
                return ATMResult.Failure("Запрос должен быть больше 0");

            if (requestedAmount > MaxAmount)
                return ATMResult.Failure($"Слишком большой запрос, максимальный запрос: {MaxAmount:N0}");

            var greedyResult = GetOptimalBanknoteCombinationGreedy(requestedAmount);
            if (greedyResult != null && greedyResult.Count > 0)
            {
                return ATMResult.Success(greedyResult);
            }

            var dynamicResult = GetOptimalBanknoteCombinationDynamic(requestedAmount);

            if (dynamicResult != null && dynamicResult.Count != 0)
            {
                return ATMResult.Success(dynamicResult);
            }

            return ATMResult.Failure($"Не удалось выдать {requestedAmount} доступными банкнотами");
        }

        private List<Banknote> GetOptimalBanknoteCombinationGreedy(long amount)
        {
            var availableBanknotes = _banknoteService.GetAvailableBanknotes();
            var result = new List<Banknote>();
            var remainingAmount = amount;

            var sortedBanknotes = availableBanknotes
                .Where(b => b.Quantity > 0)
                .OrderByDescending(b => b.Denomination)
                .ToList();

            foreach (var banknote in sortedBanknotes)
            {
                if (remainingAmount <= 0) break;

                if (banknote.Denomination <= 0)
                    continue;

                if (remainingAmount > long.MaxValue / banknote.Denomination)
                    continue;

                var maxToUse = Math.Min(banknote.Quantity, remainingAmount / banknote.Denomination);
                if (maxToUse > 0)
                {
                    if (maxToUse > long.MaxValue / banknote.Denomination)
                        continue;

                    if (result.Count > 1_000_000)
                        return [];

                    result.Add(new Banknote(banknote.Denomination, maxToUse));
                    remainingAmount -= maxToUse * banknote.Denomination;
                }
            }

            if (remainingAmount > 0)
            {
                return [];
            }

            return result;
        }

        private List<Banknote>? GetOptimalBanknoteCombinationDynamic(long amount)
        {
            var availableBanknotes = _banknoteService.GetAvailableBanknotes()
                .Where(b => b.Quantity > 0 && b.Denomination > 0)
                .OrderBy(b => b.Denomination)
                .ToList();

            if (availableBanknotes.Count == 0)
            {
                return [];
            }

            var minDenomination = availableBanknotes.Min(b => b.Denomination);
            if (amount < minDenomination)
            {
                return [];
            }

            var dp = new Dictionary<long, List<List<Banknote>>>
            {
                [0] = []
            };

            for (long i = minDenomination; i <= amount; i++)
            {
                foreach (var banknote in availableBanknotes)
                {
                    if (i >= banknote.Denomination)
                    {
                        var previousStepAmount = i - banknote.Denomination;
                        if (dp.TryGetValue(previousStepAmount, out var previousStepList))
                        {
                            var newLists = AppendToLists(previousStepList, banknote);
                            if (newLists.Count != 0)
                            {
                                if (!dp.TryGetValue(i, out var currentList))
                                {
                                    if (dp.Count > MaxDynamicCombinations)
                                    {
                                        return [];
                                    }
                                    dp[i] = newLists;
                                }
                                else
                                {
                                    foreach (var newList in newLists)
                                    {
                                        if (!currentList.Any(existingList => AreBanknoteListsEqual(existingList, newList)))
                                        {
                                            currentList.Add(newList);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return dp.TryGetValue(amount, out var value) && value?.Count > 0 ? value.FirstOrDefault() : [];
        }

        private static bool AreBanknoteListsEqual(List<Banknote> list1, List<Banknote> list2)
        {
            if (list1.Count != list2.Count)
                return false;

            foreach (var banknote in list1)
            {
                if (!list2.Contains(banknote))
                    return false;
            }

            return true;
        }

        private static List<List<Banknote>> AppendToLists(List<List<Banknote>> previousStepList, Banknote banknoteFromATM)
        {
            if (previousStepList == null)
            {
                return [];
            }
            if (previousStepList.Count == 0)
            {
                if (banknoteFromATM.Quantity > 0)
                {
                    return [[new(banknoteFromATM.Denomination, 1)]];
                }
            }

            List<List<Banknote>> result = [];

            foreach (var banknoteList in previousStepList)
            {
                var copiedList = banknoteList.Select(b => new Banknote(b.Denomination, b.Quantity)).ToList();
                var previousStepBanknote = copiedList.FirstOrDefault(b => b.Denomination == banknoteFromATM.Denomination);
                if (previousStepBanknote != null)
                {
                    if (previousStepBanknote.Quantity < banknoteFromATM.Quantity)
                    {
                        previousStepBanknote.Quantity++;
                        result.Add(copiedList);
                    }
                }
                else
                {
                    if (banknoteFromATM.Quantity > 0)
                    {
                        copiedList.Add(new Banknote(banknoteFromATM.Denomination, 1));
                        result.Add(copiedList);
                    }
                }
            }
            return result;
        }
    }
}
