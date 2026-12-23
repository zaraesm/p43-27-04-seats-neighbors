static class DoorPlace
{
    // Условие: README.md, пункт 3.
    public static string NearestToDoor(char[,] plan, int doorRow, int doorCol)
    {
        if (plan == null)
        return "нет";

        int rows = plan.GetLength(0);
        int cols = plan.GetLength(1);

        int bestDistance = int.MaxValue;
        int bestRow = -1;
        int bestCol = -1;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (plan[r, c] != '.')
                    continue;

                int distance = Math.Abs(r - doorRow) + Math.Abs(c - doorCol);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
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
