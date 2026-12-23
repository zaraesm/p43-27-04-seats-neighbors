static class Neighbors
{
    // Условие: README.md, пункт 1.
    public static int CountNeighbors(char[,] plan, int row, int col)
    {
        if (plan == null)
        return 0;
        int rows = plan.GetLength(0);
        int cols = plan.GetLength(1);
        int count = 0;

        for (int dr = -1; dr <= 1; dr++)
        {
            for (int dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0)
                    continue;

                int r = row + dr;
                int c = col + dc;

                if (r >= 0 && r < rows && c >= 0 && c < cols && plan[r, c] == 'X')
                {
                    count++;
                }
            }
        }

        return count;
    }
}
