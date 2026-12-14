namespace C50_GSat_OOP02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*a) What is the difference between a class and a struct?
             Class:
                1. Reference type
                2. support inheritance
                3. data stored in heap
            Struct:
                1. Value type
                2. doesn't support inheritance
                3. data stored in stack

            b) Why are classes more suitable than structs for large applications?
            => Because class deals with heap and data is dynamically allocated
             */
            #endregion

            #region Question 2
            /*
             * a) Which class is the parent class?
             * => "Shipment" is the parent class.
             * 
             * b) Which class is the child class?
             * => "ExpressShipment" is the child class.
             * 
             * c) What members are inherited by ExpressShipment?
             * => TrackingCode
             * 
             * d) Why is inheritance better than duplicating the same code in multiple classes?
             * => For the sake of reusability and to avoid code duplication.
             */
            #endregion
        }
    }
}
