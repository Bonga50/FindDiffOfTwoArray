using System;
using System.Collections.Generic;
using System.Text;

namespace FindDiffOfTwoArray
{
    public class FindDiffSolution
    {
        /*
         * Given two 0-indexed integer arrays nums1 and nums2, return a list answer of size 2 where:

            answer[0] is a list of all distinct integers in nums1 which are not present in nums2.
            answer[1] is a list of all distinct integers in nums2 which are not present in nums1.
            Note that the integers in the lists may be returned in any order.
         */
        public IList<IList<int>> FindDifference(int[] nums1, int[] nums2)
        {
            HashSet<int> result1 = new HashSet<int>();
            HashSet<int> result2 = new HashSet<int>();
            for (int i = 0; i < nums1.Length; i++) {
                if (nums2.Contains(nums1[i]))
                {
                    continue;
                }
                else
                {
                    result1.Add(nums1[i]);
                }
            }

            for (int i = 0; i < nums2.Length; i++) {
                if (nums1.Contains(nums2[i]))
                {
                    continue ;
                }
                else
                {
                    result2.Add(nums2[i]);
                }
            }
            
            return new List<IList<int>> { result1.ToList(), result2.ToList() };

        }
    }
}
