using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Linq;

namespace Challenge_Lab_10._2
{
    internal class Program
    {
        //You are given two integer arrays nums1 and nums2, sorted in non-decreasing order,
        //and two integers m and n, representing the number of elements in nums1 and nums2.
        //Merge nums1 and nums2 into a single array sorted in non-decreasing order.
        //The final sorted array should not be returned by the function,
        //but instead be stored inside the array nums1. nums1 has a length of m + n,
        //where the first m elements denote the elements that should be merged,
        //and the last n elements are set to 0 and should be ignored. nums2 has a length of n.
        //Status: Complete
        //Time complexity: O(nlogn) because using Merge Sort
        static void Main(string[] args)
        {
            //base case: nums2 empty, return nums1
            //base case: nums1 starts with 0 so nums1 = nums2; return nums1
            //if neither empty then add nums2 to end of nums1 and do MergSort nums1


            int[] nums1 = {1, 2 ,3, 0, 0, 0}; //actual length of this is m+n
            int[] nums2 = {2, 5, 6}; //length n
            int m = 3;
            int n = 3;
            MergeAndSortArrays(nums1, nums2, m, n);
            Console.WriteLine();

            int[] nums3 = {1};
            int[] nums4 = { };
            int a = 1;
            int b = 0;
            MergeAndSortArrays(nums3, nums4, a, b);
            Console.WriteLine();

            int[] nums5 = {0};
            int[] nums6 = {1};
            int c = 0;
            int d = 1;
            MergeAndSortArrays(nums5, nums6, c, d);
            Console.WriteLine();

            Console.ReadKey();

        }

        public static void MergeAndSortArrays(int[] nums1, int[] nums2, int m, int n)
        {
            if (n == 0)
            {
                PrintNumsArray(nums1);
            }
            else if (m == 0)
            {
                nums1 = nums2;
                PrintNumsArray(nums1);
            }
            else
            {
                ConcatArrays(nums1, nums2, m);
                Divide(nums1, 0, nums1.Length - 1);
                PrintNumsArray(nums1);
            }
        }

        public static void PrintNumsArray(int[] nums)
        {
            foreach (int i in nums)
            {
                Console.Write($"{i} ");
            }
        }      
        public static void ConcatArrays(int[] nums1, int[] nums2, int m)
        {
            int nums2Count = 0;
            for (int i = m; i < nums1.Length; i++)
            {
                nums1[i] = nums2[nums2Count];
                nums2Count++;
            }            
        }
        public static void Divide(int[] numArray, int left, int right)
        {
            if (left<right)
            {
                int mid = (left+right)/2;
                Divide(numArray, left, mid);
                Divide(numArray, mid + 1, right);
                Merge(numArray, left, mid, right);
            }
        }
        static void Merge(int[] numsArray, int left, int mid, int right)
        {
            int i = left; // first index of left arr
            int j = mid + 1; //first index of right arr
            int[] temp = new int[right + 1]; //holds merged array
            int k = left; //first index of temp
            while (i <= mid && j <= right)
            {
                if (numsArray[i] < numsArray[j])
                {
                    temp[k] = numsArray[i];
                    i++;
                }
                else
                {
                    temp[k] = numsArray[j];
                    j++;
                }
                k++;
            }
            while (i <= mid)// left sub array still has elements
            {
                temp[k] = numsArray[i];
                i++;
                k++;
            }
            while (j <= right)// right sub array still has elements
            {
                temp[k] = numsArray[j];
                j++;
                k++;
            }

            for (int x = left; x <= right; x++)// copy temp array to original array
            {
                numsArray[x] = temp[x];
            }
        }
    }    
}
