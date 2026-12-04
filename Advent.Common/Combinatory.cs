namespace Advent.Common;

public static class CombinatoryExtensions
{
    extension<T>(T[] source)
    {
        public IEnumerable<T[]> Permutations(int length)
        {
            var used = new bool[source.Length];
            var current = new T[length];

            return PermutationsGenerator(source, current, used, 0);
        }

        IEnumerable<T[]> PermutationsGenerator(T[] current, bool[] used, int depth)
        {
            if (depth == current.Length)
            {
                yield return current;
                yield break;
            }

            foreach (var i in source.Length)
            {
                if (used[i])
                    continue;

                used[i] = true;
                current[depth] = source[i];

                foreach (var result in PermutationsGenerator(source, current, used, depth + 1))
                    yield return result;

                used[i] = false;
            }
        }

        public IEnumerable<T[]> PermutationsWithRepetition(int length)
        {
            var current = new T[length];
            return GeneratePermutationsWithRepetition(source, current, 0);
        }

        IEnumerable<T[]> GeneratePermutationsWithRepetition(T[] current, int depth)
        {
            if (depth == current.Length)
            {
                yield return current;
                yield break;
            }

            foreach (var i in source.Length)
            {
                current[depth] = source[i];

                foreach (var result in GeneratePermutationsWithRepetition(source, current, depth + 1))
                    yield return result;
            }
        }

        public IEnumerable<T[]> Combinations()
            => Combinations(source, source.Length);

        public IEnumerable<T[]> Combinations(int length)
        {
            var current = new T[length];
            return GenerateCombinations(source, current, 0, 0);
        }

        IEnumerable<T[]> GenerateCombinations(T[] current, int depth, int startIndex)
        {
            if (depth == current.Length)
            {
                yield return current;
                yield break;
            }

            foreach (var i in startIndex..source.Length)
            {
                current[depth] = source[i];

                foreach (var result in GenerateCombinations(source, current, depth + 1, i + 1))
                    yield return result;
            }
        }
    }
}
