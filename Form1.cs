using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sorting_Algorithms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int[] GetInputArray()
        {
            return txtInput.Text
                .Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();
        }

        private void ShowResult(int[] arr, string pseudocode)
        {
            txtOutput.Text = "Sorted Array: " + string.Join(", ", arr);
            txtPseudocode.Text = pseudocode;
        }
        private void btnBubble_Click(object sender, EventArgs e)
        {
            int[] arr = GetInputArray();
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }

            string pseudo =
@"Insertion Sort Pseudocode:
for i = 1 to n-1
    key = arr[i]
    j = i-1
    while j >= 0 and arr[j] > key
        arr[j+1] = arr[j]
        j = j-1
    arr[j+1] = key";

            ShowResult(arr, pseudo);
        }

        private void btnSelection_Click(object sender, EventArgs e)
        {

            int[] arr = GetInputArray();
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[minIndex])
                        minIndex = j;
                }
                int temp = arr[minIndex];
                arr[minIndex] = arr[i];
                arr[i] = temp;
            }

            string pseudo =
@"Selection Sort Pseudocode:
for i = 0 to n-1
    minIndex = i
    for j = i+1 to n
        if arr[j] < arr[minIndex]
            minIndex = j
    swap arr[minIndex] and arr[i]";

            ShowResult(arr, pseudo);
        }

        private void btnMerge_Click(object sender, EventArgs e)
        {
            int[] arr = GetInputArray();
            MergeSort(arr, 0, arr.Length - 1);

            string pseudo =
@"Merge Sort Pseudocode:
if left < right
    mid = (left+right)/2
    mergeSort(arr, left, mid)
    mergeSort(arr, mid+1, right)
    merge(arr, left, mid, right)";

            ShowResult(arr, pseudo);
        }


        private void MergeSort(int[] arr, int left, int right)
        {
            if (left < right)
            {
                int mid = (left + right) / 2;
                MergeSort(arr, left, mid);
                MergeSort(arr, mid + 1, right);
                Merge(arr, left, mid, right);
            }
        }

        private void Merge(int[] arr, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            int[] L = new int[n1];
            int[] R = new int[n2];

            for (int i = 0; i < n1; i++)
                L[i] = arr[left + i];
            for (int j = 0; j < n2; j++)
                R[j] = arr[mid + 1 + j];

            int k = left, p = 0, q = 0;
            while (p < n1 && q < n2)
            {
                if (L[p] <= R[q])
                    arr[k++] = L[p++];
                else
                    arr[k++] = R[q++];
            }

            while (p < n1)
                arr[k++] = L[p++];
            while (q < n2)
                arr[k++] = R[q++];
        }

        private void btnQuick_Click(object sender, EventArgs e)
        {
            int[] arr = GetInputArray();
            QuickSort(arr, 0, arr.Length - 1);

            string pseudo =
@"Quick Sort Pseudocode:
if low < high
    pi = partition(arr, low, high)
    quickSort(arr, low, pi-1)
    quickSort(arr, pi+1, high)";

            ShowResult(arr, pseudo);
        }

        private void QuickSort(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high);
                QuickSort(arr, low, pi - 1);
                QuickSort(arr, pi + 1, high);
            }
        }

        private int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (arr[j] < pivot)
                {
                    i++;
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }

            int temp2 = arr[i + 1];
            arr[i + 1] = arr[high];
            arr[high] = temp2;

            return i + 1;
        }

        private void btnInsertion_Click(object sender, EventArgs e)
        {
            int[] arr = GetInputArray();
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }

            string pseudo =
        @"Insertion Sort Pseudocode:
for i = 1 to n-1
    key = arr[i]
    j = i-1
    while j >= 0 and arr[j] > key
        arr[j+1] = arr[j]
        j = j-1
    arr[j+1] = key";

            ShowResult(arr, pseudo);
        }
    }
}
