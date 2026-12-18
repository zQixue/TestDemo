using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

/// <summary>
/// 2017 list sort 算法
/// 主要解决2019 和 2017不同步问题
/// </summary>
public class ArraySort
{

    public static void Sort<T>(T[] array)
    {
        Sort(array, Comparer<T>.Default.Compare);
    }

    public static void Sort<T>(List<T> array)
    {
        Sort(array, Comparer<T>.Default.Compare);
    }

    public static void Sort<T>(T[] array, Comparison<T> comparison)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }
        Sort(array, array.Length, comparison);
    }

    internal static void Sort<T>(T[] array, int length, Comparison<T> comparison)
    {
        //Discarded unreachable code: IL_0048
        if (comparison == null)
        {
            throw new ArgumentNullException("comparison");
        }
        if (length <= 1 || array.Length <= 1)
        {
            return;
        }
        try
        {
            int low = 0;
            int high = length - 1;
            qsort(array, low, high, comparison);
        }
        catch (Exception innerException)
        {
            throw new InvalidOperationException("Comparison threw an exception.", innerException);
        }
    }

    private static void qsort<T>(T[] array, int low0, int high0, Comparison<T> comparison)
    {
        if (low0 >= high0)
        {
            return;
        }
        int num = low0;
        int num2 = high0;
        int num3 = num + (num2 - num) / 2;
        T val = array[num3];
        while (true)
        {
            if (num < high0 && comparison(array[num], val) < 0)
            {
                num++;
                continue;
            }
            while (num2 > low0 && comparison(val, array[num2]) < 0)
            {
                num2--;
            }
            if (num <= num2)
            {
                swap(array, num, num2);
                num++;
                num2--;
                continue;
            }
            break;
        }
        if (low0 < num2)
        {
            qsort(array, low0, num2, comparison);
        }
        if (num < high0)
        {
            qsort(array, num, high0, comparison);
        }
    }

    private static void swap<T>(T[] array, int i, int j)
    {
        T val = array[i];
        array[i] = array[j];
        array[j] = val;
    }

    /////////////////list sort /////////////////////
    ///
    public static void Sort<T>(List<T> array, Comparison<T> comparison)
    {
        if (array == null)
        {
            throw new ArgumentNullException("array");
        }
        Sort(array, array.Count, comparison);
    }

    internal static void Sort<T>(List<T> array, int length, Comparison<T> comparison)
    {
        //Discarded unreachable code: IL_0048
        if (comparison == null)
        {
            throw new ArgumentNullException("comparison");
        }
        if (length <= 1 || array.Count <= 1)
        {
            return;
        }
        try
        {
            int low = 0;
            int high = length - 1;
            qsort(array, low, high, comparison);
        }
        catch (Exception innerException)
        {
            throw new InvalidOperationException("Comparison threw an exception.", innerException);
        }
    }

    private static void qsort<T>(List<T> array, int low0, int high0, Comparison<T> comparison)
    {
        if (low0 >= high0)
        {
            return;
        }
        int num = low0;
        int num2 = high0;
        int num3 = num + (num2 - num) / 2;
        T val = array[num3];
        while (true)
        {
            if (num < high0 && comparison(array[num], val) < 0)
            {
                num++;
                continue;
            }
            while (num2 > low0 && comparison(val, array[num2]) < 0)
            {
                num2--;
            }
            if (num <= num2)
            {
                swap(array, num, num2);
                num++;
                num2--;
                continue;
            }
            break;
        }
        if (low0 < num2)
        {
            qsort(array, low0, num2, comparison);
        }
        if (num < high0)
        {
            qsort(array, num, high0, comparison);
        }
    }

    private static void swap<T>(List<T> array, int i, int j)
    {
        T val = array[i];
        array[i] = array[j];
        array[j] = val;
    }

}

