using System.Collections.Generic;
using AVS.CoreLib.Abstractions.Enums;
using AVS.CoreLib.Collections;
using Xunit;

namespace AVS.CoreLib.Tests.Collections
{
    public class RecordSetTests
    {
        private static RecordSet<int> Create(
            Sort sort = Sort.Desc)
        {
            return new RecordSet<int>(
                capacity: 100,
                comparer: Comparer<int>.Default)
            {
                Sort = sort
            };
        }

        #region Add record tests
        [Fact]
        public void Add_EmptyRecordSet_AddsRecord()
        {
            var set = Create();

            set.Add(10);

            Assert.Equal([10], set.Records);
        }

        [Fact]
        public void Add_DescendingOrder_AppendsOlderRecords()
        {
            var set = Create();

            set.Add(10);
            set.Add(8);
            set.Add(5);
            set.Add(2);

            Assert.Equal([10, 8, 5, 2], set.Records);
        }

        [Fact]
        public void Add_DescendingOrder_InsertsRecordInCorrectPosition()
        {
            var set = Create();

            set.Add(10);
            set.Add(6);
            set.Add(5);

            set.Add(8);

            Assert.Equal([10, 8, 6, 5], set.Records);
        }

        [Fact]
        public void Add_DescendingOrder_InsertsRecordAtBeginning()
        {
            var set = Create();

            set.Add(10);
            set.Add(8);
            set.Add(5);

            set.Add(12);

            Assert.Equal([12, 10, 8, 5], set.Records);
        }

        [Fact]
        public void Add_DescendingOrder_IgnoresDuplicate()
        {
            var set = Create();

            set.Add(10);
            set.Add(8);
            set.Add(5);

            set.Add(8);

            Assert.Equal([10, 8, 5], set.Records);
        }

        [Fact]
        public void Add_AscendingOrder_MaintainsSortOrder()
        {
            var set = Create(Sort.Asc);

            set.Add(5);
            set.Add(8);
            set.Add(10);
            set.Add(6);
            set.Add(2);
            set.Add(12);

            Assert.Equal([2, 5, 6, 8, 10, 12], set.Records);
        }

        [Fact]
        public void Add_AscendingOrder_IgnoresDuplicate()
        {
            var set = Create(Sort.Asc);

            set.Add(5);
            set.Add(8);
            set.Add(10);

            set.Add(8);

            Assert.Equal([5, 8, 10], set.Records);
        }

        [Theory]
        [InlineData(Sort.Desc, new[] { 10, 8, 6, 5, 2 })]
        [InlineData(Sort.Asc, new[] { 2, 5, 6, 8, 10 })]
        public void Add_RandomOrder_MaintainsUniquenessAndSortOrder(
            Sort sort,
            int[] expected)
        {
            var set = Create(sort);

            foreach (var item in new[] { 5, 10, 8, 6, 2, 8, 5, 10 })
                set.Add(item);

            Assert.Equal(expected, set.Records);
            Assert.Equal(expected.Length, set.Count);
        }

        [Fact]
        public void Add_DuplicateAtBeginning_DoesNotAddRecord()
        {
            var set = Create();

            set.Add(10);
            set.Add(8);
            set.Add(5);

            set.Add(10);

            Assert.Equal([10, 8, 5], set.Records);
        }

        [Fact]
        public void Add_DuplicateAtEnd_DoesNotAddRecord()
        {
            var set = Create();

            set.Add(10);
            set.Add(8);
            set.Add(5);

            set.Add(5);

            Assert.Equal([10, 8, 5], set.Records);
        }

        [Fact]
        public void Add_DuplicateInMiddle_DoesNotAddRecord()
        {
            var set = Create();

            set.Add(10);
            set.Add(8);
            set.Add(5);

            set.Add(8);

            Assert.Equal([10, 8, 5], set.Records);
        }
        #endregion

        #region AddRecords tests
        [Fact]
        public void AddUnOrderedRecords_AddsUniqueRecordsInCorrectOrder()
        {
            var set = Create();

            set.Add(10);
            set.Add(6);
            set.Add(2);

            var added = set.AddUnOrderedRecords(
                new List<int> { 8, 4, 12, 6, 1, 8 });

            Assert.Equal(4, added);
            Assert.Equal(
                new[] { 12, 10, 8, 6, 4, 2, 1 },
                set.Records);
        }

        [Fact]
        public void AddUnOrderedRecords_EmptySet_AddsUniqueRecords()
        {
            var set = Create();

            var added = set.AddUnOrderedRecords(
                new List<int> { 10, 8, 5, 8, 2 });

            Assert.Equal(4, added);
            Assert.Equal(new[] { 10, 8, 5, 2 }, set.Records);
        }

        [Fact]
        public void AddOrderedRecords_AddsOlderRecords()
        {
            var set = Create();

            set.Add(10);
            set.Add(8);

            var added = set.AddOrderedRecords(
                new List<int> { 6, 5, 4, 2 });

            Assert.Equal(4, added);
            Assert.Equal(
                new[] { 10, 8, 6, 5, 4, 2 },
                set.Records);
        }

        [Fact]
        public void AddOrderedRecords_AddsNewerRecords()
        {
            var set = Create();

            set.Add(8);
            set.Add(6);
            set.Add(4);

            var added = set.AddOrderedRecords(
                new List<int> { 12, 10, 9 });

            Assert.Equal(3, added);
            Assert.Equal(
                new[] { 12, 10, 9, 8, 6, 4 },
                set.Records);
        }

        [Fact]
        public void AddOrderedRecords_EmptySet_AddsAllRecords()
        {
            var set = Create();

            var added = set.AddOrderedRecords(
                new List<int> { 10, 8, 6, 4 });

            Assert.Equal(4, added);
            Assert.Equal(
                new[] { 10, 8, 6, 4 },
                set.Records);
        }

        [Fact]
        public void AddRecords_UnorderedInput_MaintainsUniqueness()
        {
            var set = Create();

            set.Add(10);
            set.Add(6);
            set.Add(2);

            var added = set.AddRecords(
                new List<int> { 8, 4, 12, 6, 1 });

            Assert.Equal(4, added);
            Assert.Equal(
                new[] { 12, 10, 8, 6, 4, 2, 1 },
                set.Records);
        }
        #endregion
    }
}
