using System.Numerics;
using System.Text;

namespace System;

public static class ArrayEx
{
    public static readonly Pos[] Offsets = [new(-1, 0), new(0, -1), new(1, 0), new(0, 1)];
    public static readonly Pos[] DiagOffsets = [new(-1, -1), new(1, -1), new(1, 1), new(-1, 1)];

    extension(string[] array)
    {
        public string[] Transposed()
            => array
                .ToArray(s => s.ToCharArray())
                .Transposed()
                .ToArray(chars => new string(chars));
    }

    extension<T>(T obj)
    {
        public bool Inside(params IEnumerable<T> items)
            => items.Contains(obj);
    }

    extension<T>(T[,] array)
    {
        public bool SequenceEqual(T[,] b)
            => array.Rank == b.Rank
                && Enumerable.Range(0, array.Rank).All(d => array.GetLength(d) == b.GetLength(d))
                && array.Cast<T>().SequenceEqual(b.Cast<T>());

        public T[,] CloneArray()
            => (T[,])array.Clone();

        public T[,] Transposed()
        {
            var result = new T[array.Height, array.Width];

            foreach (var row in array.Width)
                foreach (var col in array.Height)
                    result[col, row] = array[row, col];

            return result;
        }

        public T[,] RotatedRight()
        {
            var dst = new T[array.Height, array.Width];

            foreach (var r in array.Width)
                foreach (var c in array.Height)
                    dst[c, array.Width - 1 - r] = array[r, c];

            return dst;
        }

        public TR[,] ToArray<TR>(Func<T, TR> map)
        {
            var result = new TR[array.Width, array.Height];

            foreach (var y in array.Height)
                foreach (var x in array.Width)
                    result[x, y] = map(array[x, y]);

            return result;
        }

        public TR[,] ToArray<TR>(Func<T, Pos, TR> map)
        {
            var result = new TR[array.Width, array.Height];

            foreach (var y in array.Height)
                foreach (var x in array.Width)
                    result[x, y] = map(array[x, y], new(x, y));

            return result;
        }

        public void Fill(T value)
        {
            foreach (var y in array.Height)
                foreach (var x in array.Width)
                    array[x, y] = value;
        }

        public string ToDump(Func<T, string> format)
            => array.ToDump(Environment.NewLine, "", format);

        public string ToDump(string lineSeparator, string itemSeparator, Func<T, string> format)
        {
            var sb = new StringBuilder();

            foreach (var y in array.Height)
            {
                sb.AppendJoin(itemSeparator, array.GetRow(y).Select(format));
                sb.Append(lineSeparator);
            }

            return sb.ToString();
        }

        public string Debug()
            => array.Debug(0);

        public string Debug(int columnSize)
            => array.ToDump(Environment.NewLine, ",", a => $"{a}".PadLeft(columnSize));

        public void Dump()
            => array.Dump(Environment.NewLine, "", static a => a?.ToString() ?? "");

        public void Dump(Func<T, string> format)
            => array.Dump(Environment.NewLine, "", format);

        public void Dump(string lineSeparator, string itemSeparator, Func<T, string> format)
            => Console.WriteLine(ToDump(array, lineSeparator, itemSeparator, format));

        public IEnumerable<T> GetRow(int row)
        {
            foreach (var i in array.Width)
                yield return array[i, row];
        }

        public void SetRow(int row, IEnumerable<T> enumerable)
        {
            var x = 0;

            foreach (var item in enumerable)
            {
                array[x, row] = item;
                x++;
            }
        }

        public IEnumerable<T> GetColumn(int column)
        {
            foreach (var i in array.GetLength(1))
                yield return array[column, i];
        }

        public IEnumerable<T[]> GetColumns()
        {
            foreach (var x in array.Width)
                yield return GetColumn(array, x).ToArray();
        }

        public T Get(Pos p)
            => array[p.X, p.Y];

        public T GetOrDefault(Pos p, T defaultValue)
            => array.IsInBounds(p) ? array.Get(p) : defaultValue;

        public ref T GetRef(Pos p)
            => ref array[p.X, p.Y];

        public bool Set(Pos p, T value)
        {
            array[p.X, p.Y] = value;
            return true;
        }

        public bool Set(Index x, Index y, T value)
        {
            var xp = x.GetOffset(array.Width);
            var yp = y.GetOffset(array.Height);
            array[xp, yp] = value;
            return true;
        }

        public bool IsInBounds(Pos p)
            => p.X >= 0 && p.X < array.Width && p.Y >= 0 && p.Y < array.Height;

        public IEnumerable<Pos> EnumeratePositions()
        {
            foreach (var y in array.Height)
                foreach (var x in array.Width)
                    yield return new(x, y);
        }

        public IEnumerable<(Pos Pos, T Item)> Enumerate()
        {
            foreach (var y in array.Height)
                foreach (var x in array.Width)
                    yield return (new(x, y), array[x, y]);
        }

        public IEnumerable<T> EnumerateItems()
        {
            foreach (var y in array.Height)
                foreach (var x in array.Width)
                    yield return array[x, y];
        }

        public IEnumerable<Pos> EnumeratePositionsOf(T value)
        {
            foreach (var y in array.Height)
                foreach (var x in array.Width)
                    if (array[x, y]?.Equals(value) ?? false)
                        yield return new(x, y);
        }

        public IEnumerable<Pos> EnumeratePositionsOf(params T[] values)
        {
            foreach (var y in array.Height)
                foreach (var x in array.Width)
                    if (values.Contains(array[x, y]))
                        yield return new(x, y);
        }

        public Pos FindValue(T value)
        {
            foreach (var y in array.Height)
                foreach (var x in array.Width)
                    if (array[x, y]?.Equals(value) ?? false)
                        return new(x, y);

            throw new ArgumentOutOfRangeException(paramName: nameof(value));
        }

        public int Width
            => array.GetLength(0);

        public int Height
            => array.GetLength(1);

        public IEnumerable<Pos> Offsetted(Pos center)
            => array.Offsetted(center, Offsets);

        public IEnumerable<Pos> Offsetted(Pos center, IEnumerable<Pos> offsets)
            => offsets
                .Select(a => center + a)
                .Where(array.IsInBounds);

        public void ForEach(Action<Pos> action)
        {
            foreach (var y in array.Height)
                foreach (var x in array.Width)
                    action(new(x, y));
        }

        public Pos Size()
            => new(array.Width, array.Height);

        public IEnumerable<Pos> Deltas()
        {
            for (var dx = -1; dx <= 1; ++dx)
            {
                for (var dy = -1; dy <= 1; ++dy)
                {
                    if (dx == 0 && dy == 0)
                        continue;

                    yield return new(dx, dy);
                }
            }
        }

        public IEnumerable<Pos> Delted(Pos c)
            => array.Deltas().Select(a => a + c).Where(array.IsInBounds);

        public IEnumerable<T> EnumerateDeltedItems(Pos c)
            => array.Delted(c).Select(array.Get);
    }

    extension<T>(T[][] array)
    {
        public void Dump()
        {
            foreach (var rows in array)
                Console.WriteLine("{ " + rows.StringJoin(", ") + " },");
        }

        public T[,] ToArray2d()
        {
            var h = array.Length;
            var w = array[0].Length;
            var matrix = new T[h, w];

            foreach (var r in h)
                foreach (var c in w)
                    matrix[r, c] = array[r][c];

            return matrix;
        }

        public T[][] Transposed()
        {
            var maxCol = array.Max(r => r.Length);

            return Enumerable.Range(0, maxCol)
                .ToArray(index => array
                    .Where(row => index < row.Length)
                    .ToArray(row => row[index]));
        }
    }

    extension<T>(T[] array)
    {
        public IEnumerable<T> Stride(int index, int step)
        {
            for (var i = index; i < array.Length; i += step)
                yield return array[i];
        }

        public void Dump()
            => Console.WriteLine(array.StringJoin(", "));

        public TResult[] SelectPrevCurrNext<TResult>(
            Func<(T? Prev, T Curr, T? Next), TResult> selector)
        {
            var result = new TResult[array.Length];

            foreach (var i in array.Length)
            {
                var prev = i > 0 ? array[i - 1] : default;
                var next = i < array.Length - 1 ? array[i + 1] : default;
                result[i] = selector((prev, array[i], next));
            }

            return result;
        }

        public void ForEach(Action<T> action)
        {
            foreach (var i in array.Length)
                action(array[i]);
        }

        public IEnumerable<int> FindAllIndexes(T search)
        {
            var comparer = EqualityComparer<T?>.Default;

            foreach (var i in array.Length)
            {
                if ((comparer.Equals(array[i], default) && comparer.Equals(search, default))
                 || (!comparer.Equals(array[i], default) && array[i]!.Equals(search)))
                    yield return i;
            }
        }

        public Dictionary<TKey, T> ToDictionary<TKey>()
            where TKey : INumber<TKey>
            => array.Select((v, i) => KeyValuePair.Create(TKey.CreateChecked(i), v))
                .ToDictionary(a => a.Key, a => a.Value);
    }

    extension<TKey, TValue>(TValue[] array)
        where TKey : INumber<TKey>
    {
        public Dictionary<TKey, TValue> ToDictionary2()
           => array.Select((v, i) => KeyValuePair.Create(TKey.CreateChecked(i), v))
            .ToDictionary(a => a.Key, a => a.Value);
    }

    extension<T>(T[,] array)
        where T : IEquatable<T>
    {
        public bool TryFindSubarray(T[,] small, out Pos? pos)
        {
            var bw = array.Width;
            var bh = array.Height;
            var sw = small.Width;
            var sh = small.Height;
            pos = null;

            foreach (var i in bw - sw)
                foreach (var j in bh - sh)
                {
                    var match = true;

                    for (var x = 0; x < sw && match; ++x)
                        for (var y = 0; y < sh && match; ++y)
                            if (!array[i + x, j + y].Equals(small[x, y]))
                                match = false;

                    if (match)
                    {
                        pos = new(i, j);
                        return true;
                    }
                }

            return false;
        }
    }

    extension(Array)
    {
        public static T[] Create<T>(params T[] values)
            => values;

        public static T[] CreateAndInitialize<T>(int number, Func<int, T> creator)
                => Enumerable.Range(0, number).ToArray(creator);

        public static T[] CreateAndInitialize1D<T>(int number, T initValue)
            => Enumerable.Range(0, number).ToArray(_ => initValue);

        public static T[,] CreateAndInitialize<T>(int width, int height, T value)
        {
            var array = new T[width, height];
            array.Fill(value);
            return array;
        }

        public static T[,] CreateAndInitialize<T>(int width, int height, Func<int, int, T> func)
        {
            var array = new T[width, height];

            foreach (var y in height)
                foreach (var x in width)
                    array[x, y] = func(x, y);

            return array;
        }

        public static T[,,] CreateAndInitialize<T>(int d1, int d2, int d3, T value)
        {
            var array = new T[d1, d2, d3];
            array.Fill(value);
            return array;
        }
    }

    extension<T>(T[,,] array)
    {
        public int Width
            => array.GetLength(0);

        public int Height
            => array.GetLength(1);

        public int Breadth
            => array.GetLength(2);

        public void Fill(T value)
        {
            foreach (var x in array.Width)
                foreach (var y in array.Height)
                    foreach (var z in array.Breadth)
                        array[x, y, z] = value;
        }

        public T Get(Pos3 p)
            => array[p.X, p.Y, p.Z];

        public T Set(Pos3 p, T value)
            => array[p.X, p.Y, p.Z] = value;

        public bool IsInBounds(Pos3 p)
            => p.X >= 0 && p.X < array.Width
            && p.Y >= 0 && p.Y < array.Height
            && p.Z >= 0 && p.Z < array.Breadth;
    }

    extension(bool[,] array)
    {
        public string ToDump()
            => array.ToDump(Environment.NewLine, "", a => a ? "#" : ".");

        public void Dump()
            => Console.WriteLine(array.ToDump());

        public bool[,] Flooded(Pos pos)
        {
            var flooded = array.CloneArray();
            flooded.Flood(pos);
            return flooded;
        }

        public void Flood(Pos pos)
        {
            List<Pos> floodPoints = [pos];
            List<Pos> nextPoints = [];

            do
            {
                var items =
                    from p in floodPoints
                    from p2 in array.Delted(p)
                    where !array.Get(p2)
                    select p2;

                foreach (var p2 in items)
                {
                    array.Set(p2, true);
                    nextPoints.Add(p2);
                }

                (nextPoints, floodPoints) = (floodPoints, nextPoints);
                nextPoints.Clear();
            }
            while (floodPoints.Count > 0);
        }

        public bool IsInside(Pos pos)
        {
            if (array.Get(pos))
                return true;

            var copy = (bool[,])array.Clone();

            List<Pos> floodPoints = [pos];
            List<Pos> nextPoints = [];

            do
            {
                var items =
                    from p in floodPoints
                    from p2 in copy.Deltas().Select(a => a + p)
                    select p2;

                foreach (var p2 in items)
                {
                    if (!copy.IsInBounds(p2))
                        return false;

                    if (!copy.Get(p2))
                    {
                        copy.Set(p2, true);
                        nextPoints.Add(p2);
                    }
                }

                (nextPoints, floodPoints) = (floodPoints, nextPoints);
                nextPoints.Clear();
            }
            while (floodPoints.Count > 0);

            return true;
        }
    }
}

public static class ArraySegment
{
    public static ArraySegment<T> From<T>(T[] array, int start, int count)
        => new(array, start, count);
}
