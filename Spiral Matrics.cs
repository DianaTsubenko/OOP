using System;

public class SpiralMatrix
{
    public static int[,] GetMatrix(int size)
    {
        int[,] matrix = new int[size, size];
        int value = 1;
        int top = 0;
        int bottom = size - 1;
        int left = 0;
        int right = size - 1;

        while (top <= bottom && left <= right)
        {
            // Зліва направо
            for (int i = left; i <= right; i++)
                matrix[top, i] = value++;
            top++;

            // Зверху вниз
            for (int i = top; i <= bottom; i++)
                matrix[i, right] = value++;
            right--;

            // Справа наліво
            if (top <= bottom)
            {
                for (int i = right; i >= left; i--)
                    matrix[bottom, i] = value++;
                bottom--;
            }

            // Знизу вгору
            if (left <= right)
            {
                for (int i = bottom; i >= top; i--)
                    matrix[i, left] = value++;
                left++;
            }
        }

        return matrix;
    }
}