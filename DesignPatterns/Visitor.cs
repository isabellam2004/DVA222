using System.Text;
using System.Collections;

namespace DesignPatterns
{
    interface IVisitable        // Interface for elements/objects that can be visited by a visitor
    {
        void Accept(IVisitor vtor); // Requires an Accept method that takes a visitor as an argument
    }

    interface IVisitor      // Interface for visitors that can visit elements/objects
    {
        void Visit(Literal elem);   // Requires a Visit method for each type of element/object that can be visited 
        void Visit(Add elem);
        void Visit(Mul elem);
        void Visit(Div elem);
        void Visit(Fct elem);
        void Visit(Max elem);
    }

    class Evaluator : IVisitor  // Visitor that evaluates the expression represented by the elements/objects (Does whatever calculation is necessary to evaluate the expression)
    {
        public Evaluator(IVisitable t)  // Constructor that takes a visitable element/object and evaluates it
        {
            s = new Stack<int>();
            t.Accept(this);
        }

        public void Visit(Literal e)
        {
            s.Push(e.Value);
        }
        public void Visit(Add e)
        {
            e.Left.Accept(this);
            int left = s.Pop();

            e.Right.Accept(this);
            int right = s.Pop();

            s.Push(left + right);
        }
        public void Visit(Mul e)
        {
            e.Left.Accept(this);
            int left = s.Pop();

            e.Right.Accept(this);
            int right = s.Pop();

            s.Push(left * right);
        }
        public void Visit(Div e)
        {
            e.Left.Accept(this);    // Accepts the inparameter which will add the value in Left to the stack
            int left = s.Pop();     // Pops the value and stroes it in the left variable

            e.Right.Accept(this);   // Same with the value stored in Right
            int right = s.Pop();
            if (right == 0)         // Checks if division by zero is tried
                throw new DivideByZeroException();

            s.Push(left / right);   // Pushes left divided by right to the stack
        }
        public void Visit(Fct e)
        {
            e.Value.Accept(this);
            int value = s.Pop();    // Stroes value of the inparameter
            if (value < 0)          // Checks if factorial of negative value is tried
                throw new FactorialOfNegativeException("Cannot calculate factorial of negatives.");

            int factorial = 1;
            for (int i = 1; i <= value; i++)    // Calculates the factorial of the value
                factorial *= i;

            s.Push(factorial);    // Pushes the factorial
        }
        public void Visit(Max e)
        {
            IEnumerator<IVisitable> iterator = e.GetEnumerator(); // Creates an enumerator for the Max operation to iterate through the arguments

            iterator.MoveNext();    // Moves to the first argument and accepts it, which will push its value to the stack
            iterator.Current.Accept(this);
            int max = s.Pop();

            while(iterator.MoveNext())  // Iterates through the remaining arguments, accepting each one and comparing its value to the current max
            {
                iterator.Current.Accept(this);
                int current = s.Pop();
                if (current > max)
                    max = current;
            }
            s.Push(max);    // Pushes the maximum value found to the stack
        }

        public void Clear() => s.Clear();

        public override string ToString() => s.Peek().ToString();

        private Stack<int> s;
    }

    class Stringifier : IVisitor    // Visitor that converts the expression represented by the elements/objects into a string representation
    {
        public Stringifier(IVisitable t)
        {
            s = new StringBuilder();
            t.Accept(this);
        }

        public void Visit(Literal e)
        {
            s.Append(e.Value);
        }
        public void Visit(Add e)
        {
            s.Append("(");
            e.Left.Accept(this);
            s.Append("+");
            e.Right.Accept(this);
            s.Append(")");
        }
        public void Visit(Mul e)
        {
            e.Left.Accept(this);
            s.Append("*");
            e.Right.Accept(this);
        }
        public void Visit(Div e)
        {
            // The sequence bellow will create the string "Left.Value/Right.Value"
            e.Left.Accept(this);
            s.Append("/");
            e.Right.Accept(this);
        }
        public void Visit(Fct e)
        {
            // The sequence bellow will create the string (Value)!
            s.Append("(");
            e.Value.Accept(this);
            s.Append(")!");
        }
        public void Visit(Max e)
        {
            s.Append("max{");

            IEnumerator<IVisitable> iterator = e.GetEnumerator();   // Creates an enumerator for the Max operation to iterate through the arguments
            iterator.MoveNext();
            iterator.Current.Accept(this);  // Accepts the first argument and appends its string representation to the StringBuilder
            while (iterator.MoveNext())  // Iterates through the remaining arguments, accepting each one and appending a comma between them
            {
                s.Append(",");
                iterator.Current.Accept(this);
            }

            s.Append("}");
        }

        public void Clear() => s.Clear();

        public override string ToString() => s.ToString();

        private StringBuilder s;
    }

    class Literal : IVisitable
    {
        public readonly int Value;

        public Literal(int Value)
        {
            this.Value = Value;
        }

        public void Accept(IVisitor vtor) => vtor.Visit(this);
    }

    class Mul : IVisitable
    {
        public Mul(IVisitable Left, IVisitable Right)
        {
            this.Left = Left;
            this.Right = Right;
        }

        public void Accept(IVisitor vtor) => vtor.Visit(this);

        public readonly IVisitable Left, Right;
    }

    class Add : IVisitable
    {
        public Add(IVisitable Left, IVisitable Right)
        {
            this.Left = Left;
            this.Right = Right;
        }

        public void Accept(IVisitor vtor) => vtor.Visit(this);

        public readonly IVisitable Left, Right;
    }

    class Div : IVisitable
    {
        // Constructor that takes two visitable elements/objects representing the left and right operands of the division operation
        public Div(IVisitable Left, IVisitable Right)
        {
            this.Left = Left;
            this.Right = Right;
        }

        public void Accept(IVisitor vtor) => vtor.Visit(this);

        public readonly IVisitable Left, Right;
    }

    class Fct : IVisitable
    {
        public readonly IVisitable Value;

        // Constructor that takes a visitable element/object representing the operand of the factorial operation
        public Fct(IVisitable Value)
        {
            this.Value = Value;
        }

        public void Accept(IVisitor vtor) => vtor.Visit(this);
    }

    class Max : IVisitable, IEnumerable<IVisitable>     // Max operation class that implements IVisitable and IEnumerable<IVisitable> to allow iteration through its arguments
    {
        private readonly List<IVisitable> Arguments;

        public Max(IEnumerable<IVisitable> arguments)
        {
            this.Arguments = new List<IVisitable>(arguments);
            if (Arguments.Count == 0)
                throw new ArgumentException("No arguments provided for Max operation.");
        }
        
        public IEnumerator<IVisitable> GetEnumerator() => new MaxIterator(Arguments);

        public void Accept(IVisitor vtor) => vtor.Visit(this);

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
    
    class FactorialOfNegativeException : ArgumentException
    {
        // Two constructors for if an exception message is added or not
        public FactorialOfNegativeException()
        {
            Console.WriteLine($"FactorialOfNegativeException");
        }
        public FactorialOfNegativeException(string str)
        {
            Console.WriteLine(str);
        }
    }

    class MaxIterator : IEnumerator<IVisitable>     // Iterator for the Max operation
    {
        private readonly List<IVisitable> Arguments;
        private int currentPosition = -1;   // Because movenext is called before current

        public MaxIterator(List<IVisitable> arguments)
        {
            this.Arguments = arguments;
        }

        public bool MoveNext()  // Moves to the next argument in the list and returns true if there is a next argument, false otherwise
        {
            if (currentPosition < -1 || currentPosition > Arguments.Count)
                throw new InvalidOperationException("Position is out of bounds.");
            if (currentPosition >= Arguments.Count)
                return false;

            currentPosition++;
            return (currentPosition < Arguments.Count);
        }

        public IVisitable Current
        {
            get { return Arguments[currentPosition]; }
        }

        public void Reset()
        {
            currentPosition = -1;
        }

        void IDisposable.Dispose() { }

        object IEnumerator.Current => Current;
    }

    //class Program
    //{
    //    static void Main()
    //    {
    //        IVisitable t = new Mul(new Literal(7), new Div(new Literal(8), new Literal(2)));
    //        //IVisitable t = new Fct(new Literal(5));
    //        Console.WriteLine(new Stringifier(t) + "=" + new Evaluator(t));

    //        //IVisitable t2 = new Max(new List<IVisitable> { new Literal(5), new Add(new Literal(4), new Literal(3)), new Mul(new Literal(2), new Literal(3))});
    //        //Console.WriteLine(new Stringifier(t2) + "=" + new Evaluator(t2));
    //        //IVisitable t2 = new Max(new List<IVisitable>());
    //    }
    //    // End results is represented by stringifier = evaluator, where stringifier is the string representing the original expression and evaluator is the result of the evaluation of the expression.
    //}
}
