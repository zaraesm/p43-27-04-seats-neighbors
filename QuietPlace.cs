static class QuietPlace
{
    // Условие: README.md, пункт 2.
    public static string QuietestSeat(char[,] plan)
    {
        if (plan == null)
        return "нет";

        int rows = plan.GetLength(0);
        int cols = plan.GetLength(1);

        int bestNeighbors = int.MaxValue;
        int bestRow = -1;
        int bestCol = -1;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (plan[r, c] != '.')
                    continue;

                int neighbors = Neighbors.CountNeighbors(plan, r, c);
                if (neighbors < bestNeighbors)
                {
                    bestNeighbors = neighbors;
                    bestRow = r;
                    bestCol = c;
                }
            }
        }

        if (bestRow == -1)
            return "нет";

        return $"ряд {bestRow + 1}, место {bestCol + 1}";
    }
}
