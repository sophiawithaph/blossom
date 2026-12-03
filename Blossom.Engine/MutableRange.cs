namespace Blossom.Engine
{
    public class MutableRange<T>(T minimum, T maximum) where T : IComparable<T>
    {
        //public T Value
        //{
        //    get;
        //    set
        //    {
        //        // Adjust the value if needed to keep it within the range.
        //        if (Comparer<T>.Default.Compare(value, Minimum) < 0)
        //            value = Minimum;
        //        else if (Comparer<T>.Default.Compare(value, Maximum) > 0)
        //            value = Maximum;

        //        field = value;
        //    }
        //}

        public T Minimum { get; set; } = minimum;
        public T Maximum { get; set; } = maximum;

        //public MutableRange(T minimum, T maximum, T starting)
        //{
        //    Value = starting;
        //}
    }
}
