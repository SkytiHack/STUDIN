public class SpiralMatrix
{
    public static int[,] GetMatrix(int size)
    {
        var matrix = new int[size, size];
        int[] dr = { 0, 1, 0, -1 };
        int[] dc = { 1, 0, -1, 0 };
        int r = 0, c = 0, d = 0;

        for (int n = 1; n <= size * size; n++)
        {
            matrix[r, c] = n;
            int nr = r + dr[d], nc = c + dc[d];
            if (nr < 0 || nr >= size || nc < 0 || nc >= size || matrix[nr, nc] != 0)
            {
                d = (d + 1) % 4;
                nr = r + dr[d];
                nc = c + dc[d];
            }
            r = nr;
            c = nc;
        }
        return matrix;
    }
}
