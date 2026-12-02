using Bushido.Entities;

namespace Bushido.Lib
{
    public static class Chaveamento
    {
        public static int[] OrdemChave(int tamanho)
        {
            var ordem = new[] { 1 };
            while (ordem.Length < tamanho)
            {
                var n = ordem.Length * 2;
                var nova = new int[n];
                for (var i = 0; i < ordem.Length; i++)
                {
                    nova[i * 2]     = ordem[i];
                    nova[i * 2 + 1] = n + 1 - ordem[i];
                }
                ordem = nova;
            }
            return ordem;
        }

        public static int ProximoPotenciaDe2(int n)
        {
            var t = 1;
            while (t < n) t <<= 1;
            return t;
        }

	public static int[] Distribuir(int qtdInscritos)
        {
            var tamanho = ProximoPotenciaDe2(qtdInscritos);
            var ordem = OrdemChave(tamanho);
            var slots = new int[tamanho];

            for (var i = 0; i < tamanho; i++)
                slots[i] = ordem[i] <= qtdInscritos ? ordem[i] - 1 : -1;

            return slots;
        }
        public static void Propagar<T>(List<T> lutas,
            Func<T, int> rodada, Func<T, int> ordem,
            Func<T, StatusLuta> status, Func<T, string?> vencedor,
            Func<T, int?> slotA, Action<T, int?> setA,
            Func<T, int?> slotB, Action<T, int?> setB,
            Action<T, StatusLuta> setStatus)
        {
            foreach (var l in lutas
                .Where(x => status(x) == StatusLuta.Concluida && vencedor(x) is not null)
                .OrderBy(rodada).ThenBy(ordem).ToList())
            {
                var alvo = lutas.FirstOrDefault(x =>
                    rodada(x) == rodada(l) + 1 && ordem(x) == ordem(l) / 2);
                if (alvo is null) continue;

                var v = vencedor(l) == "A" ? slotA(l) : slotB(l);

                if (ordem(l) % 2 == 0) setA(alvo, v);
                else                   setB(alvo, v);

                if (slotA(alvo) is not null && slotB(alvo) is not null)
                    setStatus(alvo, StatusLuta.Pronta);
            }
        }

        public static string NomeRodada(int rodada, int total)
            => rodada == total      ? "Final"
             : rodada == total - 1  ? "Semifinal"
             : rodada == total - 2  ? "Quartas de final"
             : $"Rodada {rodada}";
    }
}
