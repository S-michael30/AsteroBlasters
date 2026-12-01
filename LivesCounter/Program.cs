using Microsoft.Win32.SafeHandles;
using System;
using System.Data;
using System.Threading.Channels;

namespace MyFirstProjectInCSharp
{

    class Program
    {

        /*
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Green;
            Console.WriteLine("I like pizza broski.");
            Console.WriteLine("It's really good!");
            Console.Beep();
          
        }
        */

        /*
        static void Main(string[] args) 
        {

            Console.Write("Hey"); // Den allazei grammi  

            Console.WriteLine("Hey bro"); // Allazei i grammi meta apo to value

            Console.WriteLine("My name is \t Kost\bas and yours?"); // \t tab character +  \b backspace character)

            Console.WriteLine("My name is \n Sotiris \t "); // \n changes line

            Console.ReadKey(); // program won't end until you input a value

        }
        */

        /*
        static void Main(string[] args) 
        {

        int x; // declaration
        x = 123; // initialization

        int y = 321; // declaration + initialization

        Console.Write(x);
        Console.Write(y);

        int z = x + y;

        int age = 21 // whole integer
        double height = 300.5 // decimal number
        bool alive = true;  // true or false
        char symbol = '@';
        String name = "Sotiris";

        Console.WriteLine("Hello your name is: " + name);
        Console.WriteLine("Your age is: " + age);
        Console.WriteLine("Your height is: " + height);
        Console.WriteLine("Are you alive? " + alive);
        Console.WriteLine("Your symbol is: " + symbol);


        String username = symbol + name;

        Console.WriteLine("Your username is: " + username);



        for (int i = 0; i < z; i++)
        {
            Console.WriteLine(i);
        }
        Console.ReadKey();
        }

        */


        /*
        static void Main(string[] args)
        {

        // constants = immutable values which are known at compile time
        // and do not change for the life of the program.

        const double pi = 3.14159;

        Console.WriteLine(pi);

        // type casting = Converting a value to a different data type 
        //                Useful when we accept user input (string)
        //                Different data types can do different things.

        double a = 3.14;
        int b = Convert.ToInt32(a);

        Console.WriteLine(a.GetType());
        Console.WriteLine(b.GetType());

        int c = 123;
        double d = Convert.ToDouble(c) + 0.1;

        Console.WriteLine(c.GetType());
        Console.WriteLine(d.GetType());


        int e = 321;
        String f = Convert.ToString(e);


        Console.WriteLine(f.GetType());

        String g = "$";
        char h = Convert.ToChar(g);

        Console.WriteLine(h.GetType());

        String i = "True";
        bool j = Convert.ToBoolean(i);

        Console.WriteLine(j.GetType());


        Console.ReadKey();

        }
        */


        /*
        static void Main(string[] args)
        {

            Console.WriteLine("What's your name?");
            String name = Console.ReadLine();

            Console.WriteLine("What's your age?");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Hello " + name);
            Console.WriteLine("You are " + age "years old ");


            Console.ReadKey();

        }
        */

        /*
        static void Main(string[] args)
        {

            int friends = 20;

            // friends = friends + 2;
            // friends += 2;
            // friends++;

            // friends = friends - 1;
            // friends -= 1;
            // friends--;


            //friends = friends * 2;
            //friends *= 2;

            //friends = friends / 2;
            // friends /= 2;

            //int remainder = friends % 3;

            Console.WriteLine(friends);

            Console.ReadKey();


        }

        */



        /*

        static void Main(string[] args) 
        {

            double x = 3.99;
            double y = 5;

            // double a = Math.Pow(x, 2);


            // double b = Math.Sqrt(x);


            // double c = Math.Abs(x);


            // double d = Math.Round(x);


            // double e = Math.Ceiling(x);


            // double f = Math.Floor(x);



            // double g = Math.Max(x, y);


            // double h = Math.Min(x, y);

            //Console.WriteLine(a);   
            //Console.WriteLine(b);
            //Console.WriteLine(c);
            //Console.WriteLine(d);
            //Console.WriteLine(e);
            //Console.WriteLine(f);
            //Console.WriteLine(g);
            //Console.WriteLine(h);



            Console.ReadKey();

        }



        */


        /*

        static void Main(string[] args)
        {

            Random random = new Random();

            int num1 =  random.Next(1, 21);
            int num2 = random.Next(1, 21);
            int num3 = random.Next(1, 21);


            //double num = random.NextDouble();

            Console.WriteLine(num1);
            Console.WriteLine(num2);
            Console.WriteLine(num3);


            Console.ReadKey();


        }

        */


        /*

        static void Main(string[] args)
         {


             Console.WriteLine("Enter side A: ");
             double a = Convert.ToDouble(Console.ReadLine());


             Console.WriteLine("Enter side B: ");
             double b = Convert.ToDouble(Console.ReadLine());


             double c = Math.Sqrt((a * a) + (b * b));

             Console.WriteLine("The hypotenuse is: " + c);


             Console.ReadKey();
         }


         */


        /*
        static void Main(string[] args)
        {

            String fullName = "Sotiris Michael";
            String phoneNumber = "123-456-7890";


            //fullName = fullName.ToUpper();
            //fullName = fullName.ToLower();

            //Console.WriteLine(fullName);

            // phoneNumber = phoneNumber.Replace("-", "/");
            // Console.WriteLine(phoneNumber);


            // String userName = fullName.Insert(0, "Mr.");
            // Console.Write(userName);

            //Console.WriteLine(fullName.Length);


            String firstName = fullName.Substring(0, 3);
            String lastName = fullName.Substring(4, 3);


            Console.WriteLine(firstName);
            Console.WriteLine(lastName);

           Console.ReadKey();
        }

        */
        /*
        static void Main(string[] args)
        {

            // if statement = a basic form of decision making

            Console.WriteLine("Please enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age >= 18)
            {

                 Console.WriteLine("You are now signed up!")


            }
            else if(age > 100) 
            {

                Console.WriteLine("You are too old to sign up!");

            }
            else if(age < 0)
            {

                Console.WriteLine("You haven't been born yet!");



            }

            else
            {

                Console.WriteLine("You must be 18+ to sign up!");

            }


        }

        */


        /*


        static void Main(string[] args)
        {
            .// switch = an efficient alternative to many else if statements

            Console.WriteLine("What day is it today?");
            String day = Console.ReadLine();

            switch (day)
            {

                case "Monday":
                    Console.WriteLine("It's Monday!");
                    break;
                case "Tuesday":
                    Console.WriteLine("It's Tuesday!");
                    break;
                case "Wednesday":
                    Console.WriteLine("It's Wednesday!");
                    break;
                case "Thursday":
                    Console.WriteLine("It's Thursday!");
                    break;
                case "Friday":
                    Console.WriteLine("It's Friday!");
                    break;
                case "Saturday":
                    Console.WriteLine("It's Saturday!");
                    break;
                case "Sunday":
                    Console.WriteLine("It's Sunday!");
                    break;
                default:
                    Console.WriteLine(day + " is not a day!");
                    break;

            }

            Console.ReadKey(); 

        */

        /*
        static void Main(string[] args)
        {

            // logical operators = Can be used to check
            //                     if more than 1 condition is true/false


            // && (AND)
            // || (OR)

            Console.WriteLine("What's the temperature outside: (C)");
            double temp = Convert.ToDouble(Console.ReadLine());

            if (temp >= 10 && temp <= 25)
            {

                Console.WriteLine("It's warm outside!");

            }
            else if (temp <= -50 || temp >= 50)
            {

                Console.WriteLine("DO NOT GO OUTSIDE");

            }


            Console.ReadKey();

        }
        */


        /*
        static void Main(string[] args)
        {

            // while loop = repeats some code while some condition remains true


            String name = Console.ReadLine();

            while (name == "")
            {

                Console.Write("Enter your name: "));
                name = Console.ReadLine();

            }
            Console.WriteLine("Hello " + name);

            Console.ReadKey();
        }
        */




        /*
        static void Main(string[] args)
        {


            // for loop = repeats some code a FINITE amount of times

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }

            for( int i = 10;  i > 0; i--)
            {

                Console.WriteLine(i);

            }
            Console.ReadKey();
        } 
        */



        /*

        static void Main(string[] args)
        {
            // nested loops = loops inside of other loops
            //                 Uses vary. Used a lot in sorting algorithms


            Console.Write("How many rows?: ");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.Write("How many columns? : ");
             int columns = Convert.ToInt32(Console.ReadLine());

            Console.Write("What symbol: ");
            String symbol = Console.ReadLine();

            for (int i = 0; i < rows; i++)
            {

                for (int j = 0; j < columns; j++)
                {

                    Console.Write(symbol);


                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
        */



        /*
        static void Main(string[] args)
        {

            Random random = new Random();

            bool playAgain = true;
            int min = 1;
            int max = 100;
            int guess;
            int number;
            int guesses;

            while (playAgain == true)
            {
                guess = 0;
                guesses = 0;
                response = "";
                number = random.Next(min, max + 1);

                while (guess != number) 
                {

                    Console.WriteLine("Guess a number between" + min + " - " + max + " : ");
                    guess = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Guess: " + guess);


                    if ( guess > number )
                    {

                        Console.WriteLine(guess + " is too high! ");
                    }
                    else if ( guess < number)
                    {


                        Console.WriteLine(guess + " is too low!");
                    }
                    guess++;

                }
                Console.WriteLine("Number: " + number);
                Console.WriteLine("YOU WIN");
                Console.WriteLine("Guesses: " + guesses);

                Console.WriteLine("Would you like to play again?(Y/N): ");
                response = Console.ReadLine();
                response = response.ToUpper();

                if (response == "Y")
                {

                    playAgain = true;
                }
                else
                {
                    playAgain = false;

                }
            }


            Console.WriteLine("Thanks for playing! ... I guess");

            Console.ReadKey();
        }

        */

        /*
        static void Main(string[] args) 
        {

            Random random = new Random();
            bool playAgain = true;
            String player;
            String computer;
            String answer;

            while (playAgain)
            {
                player = "";
                computer = "";
                answer = "";    

                while (player != "ROCK" && player != "PAPER" && player != "SCISSORS")
                {
                    Console.WriteLine("Enter ROCK, PAPER, or SCISSORS: ");
                    player = Console.ReadLine();
                    player = player.ToUpper();
                }

                int randomNum = random.Next(1, 4);
                switch (randomNext(1, 4))
                {
                    case 1:
                        computer = "ROCK";
                        break;
                    case 2:
                        computer = "PAPER";
                        break;
                    case 3:
                        computer = "SCISSORS";
                        break;
                }

                Console.WriteLine("Player: " + player);
                Console.WriteLine("Computer: " + player);

                switch (player)
                {

                    case "ROCK":

                        if (computer == "ROCK")
                        {
                            Console.WriteLine("It's a draw!");
                        }
                        else if (computer == "PAPER")
                        { 
                            Console.WriteLine("You lose!");
                        }
                        else
                        {
                            Console.WriteLine("You win!");
                        }
                        break;
                    case "PAPER":
                        if (computer == "ROCK")
                        {
                            Console.WriteLine("You win!");
                        }
                        else if (computer == "PAPER")
                        {
                            Console.WriteLine("It's a draw!");
                        }
                        else
                        {
                            Console.WriteLine("You lose!");
                        }
                        break;
                    case "SCISSORS":
                        if (computer == "ROCK")
                        {
                            Console.WriteLine("You win!");
                        }
                        else if (computer == "PAPER")
                        {
                            Console.WriteLine("You lose!");
                        }
                        else
                        {
                            Console.WriteLine("It's a draw!");
                        }
                        break;

                }

                Console.Write("Would you like to play again (Y/N): ");
                answer = Console.ReadLine();
                answer = answer.ToUpper();

                if ( answer == "Y" )
                {   
                    playAgain = true;
                }
                else 
                {
                    playAgain = false;
                }
            }      

            Console.WriteLine("Thanks for playing");
            Console.ReadKey();  

        }
        */


        /*
        static void Main(string[] args) 
        {

            double num1 = 0;
            double num2 = 0;
            double result = 0;

            Console.WriteLine("--------------------");
            Console.WriteLine("Calculator Program");
            Console.WriteLine("--------------------");


            Console.WriteLine("Enter number 1: ");
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter number 2: ");
            num2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter an option: ");
            Console.WriteLine("\t+ : Add");
            Console.WriteLine("\t- : Subtract");
            Console.WriteLine("\t* : Multiply");
            Console.WriteLine("\t/ : Divide");

            switch(Console.ReadLine()) 
            {

                case "+":
                    result = num1 + num2;
                    Console.WriteLine($"Your result: {num1} + {num2} = " + result);
                    break;
                case "-":
                    result = num1 - num2;
                    Console.WriteLine($"Your result: {num1} + {num2} = " + result);
                    break;
                case "*":
                    result = num1 * num2;
                    Console.WriteLine($"Your result: {num1} + {num2} = " + result);
                    break;
                case "/":
                    result = num1 / num2;
                    Console.WriteLine($"Your result: {num1} + {num2} = " + result);
                    break;


            }


        }

        */

        /*
        static void Main(string[] args)
         {

            // array = a variable that can store multiple values. fixed size

            string[] cars new string[3];

           //String[] cars = {  "BMW", "Mustang", "Corvette"};

            cars[0] = "Tesla";
            cars[1] = "Mustang";
            cars[2] = "Corvette";

            for (int i = 0; i < cars.Length; i++) 
            {

                Console.WriteLine(cars[i]);


            }

            Console.ReadKey();          


        }
        */


        /*
        static void Main(string[] args) 
        {

            // foreach loop = a simpler way to iterate over an array, but it's less flexible

            String[] cars = { "BMW", "Mustang", "Corvette" };

            for (int i = 0; i < cars.Length; i++) 
            {

                Console.WriteLine(cars[i]);

            }

            foreach (string car in cars)
            {
                Console.WriteLine(car);
            }

        }


        */

        /*
        static void Main(string[] args) 
        {

            // method = performs a section of codem whenever it's called "invoked".
            // benefit = Let's us reuse code w/o writing it multiple times

            String name = "Sotiris";
            int age = 16;
            singHappyBirthday(name, age);

            Console.ReadKey();
        }
        static void singHappyBirthday(String name, int age)
        {
            Console.WriteLine("Happy birthday to you!");
            Console.WriteLine("Happy birthday to you!");
            Console.WriteLine("Happy birthday dear" + name);
            Console.WriteLine("Happy birthday to you!");
            Console.WriteLine();
        }

        */


        /*

        static void Main(string[] args)
        {
            // return = returns data back to the place where a amethod is invoked


            double x;
            double y;
            double result;

            Console.WriteLine("Enter in number 1: ");
            x = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter in number 2: ");
            y = Convert.ToDouble(Console.ReadLine());

            result = Multiply(x, y);

            Console.WriteLine(result);





            // method overloading = methods share same name, but different parameters
            //                      name + parameters = signature
            //                      method must have a unique signature

            double total;

            total = Multiply(2, 3, 4);

            Console.WriteLine(total);
            Console.ReadKey();
        }
        /*
        static void Multiply(double x, double y)

        {

            double z = x * y;
            return z;

        }


        static double Multiply(double a, double b)
        {
            return a * b;
        }   
        static double Multiply(double a, double b, double c)
        {
            return a * b * c;
        }

        */

        /*
        static void Main(string[] args)
        {

            // params keyword = a metho parameter that takes a variable number of arguments.
            //                  The parameter type must be a single - dimensional array

            double total = CheckOut(3.99, 5.75, 15, 1.00, 10.25);

            Console.WriteLine(total);
            Console.ReadKey();
        }

        static double CheckOut(params double[] prices)
        {
            double total = 0;

            foreach (double price in prices)
            {
                total += price;
            }

            return a;
        }

        }
        */

        /*
        static void Main(string[] args)
        {
            // exception = errors that occur during execution

            //      try = try some code that is considered "dangerous"
            //      catch = catches and handles exceptions when they occur
            //      finally = always executes regardless if exception is caught or not

            int x;
            int y;
            double result;


            try
            {
                Console.Write("Enter number 1: ");
                x = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter number 2: ");
                y = Convert.ToInt32(Console.ReadLine());

                result = x / y;

                Console.WriteLine("result: " + result);

            }
            catch (FormatException e)
            {
                Console.WriteLine("Enter ONLY numbers PLEASE!");
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine("You can't divide by zero IDIOT!");
            }
            catch (Exception e)
            {
                Console.WriteLine("Something went wrong!"); 
            }
            finally
            {
                Console.WriteLine("Thanks for visiting!");
            }
            Console.ReadKey();
        }
        */


        /*
        static void Main(string[] args)
        {

            // conditional operator = used in conditional assignment if a condition is true/false

            // (condition) ? x : y

            double temperature = 20;
            String message;


        message = (temperature >= 15) ? "It's warm outside!" : "It's cold outside!";

            Console.WriteLine((temperature >= 15) ? "It's warm outside!" : "It's cold outside!");   
            Console.ReadKey();
        }

        */

        /*
        static void Main(string[] args)
        {
            // string interpolation = allows us to insert variables into a string literal
            //                         precede a string literal with $
            //                         {} are placeholders


            String firstName = "Sotiris";
            String lastName = "Michael";
            int age = 16;

            //Console.WriteLine("Hello " + firstName + " " + lastName + ".");
            //Console.WriteLine("You are " + age + " years old.");

            Console.WriteLine($"Hello {firstName} {lastName}.");
            Console.WriteLine($"You are {age,-10} old.");

            Console.ReadKey();
        }

        */


        /*
        static void Main(string[] args)
        {
            String[] ford = { "Mustang", "F-150", "Explorer" };
            String[] chevy = { "Corvette", "Camaro", "Silverado" };
            String[] toyota = { "Corolla", "Camry", "Rav4" };

            String[,] parkingLot = { { "Mustang", "F-150", "Explorer" },
                                     { "Corvette", "Camaro", "Silverado" },
                                     { "Corolla", "Camry", "Rav4" }
                                    };

            parkingLot[0, 2] = "Fusion";
            parkingLot[2, 0] = "Tacoma";

            foreach(String car in parkingLot)
            {
                Console.WriteLine(car);
            }

            for (int i = 0; i < parkingLot.GetLength(0); i++)
            {
                for(int j = 0; j < parkingLot.GetLength(1); j++)
                {
                    Console.Write(parkingLot[i, j] + " ");
                }
            }
            Console.ReadKey();
        }

        */


        /*
        static void Main(string[] args)
        {
            // class = A bundle of related code.
            //         Can be used as a blueprint to create objects(OOP)

            Math.Round(3.14);
            Math.Abs(-3.14);
            Math.Pow(2, 3);

            Console.ReadKey();
        }
        static class Messages
        {

           static void Hello()
            {

                Console.WriteLine("Hello! Welcome to the program");
            }

           static void Waiting()
            {

                Console.WriteLine("I am waiting for something");
            }

           static void Bye()
            {

                Console.WriteLine("Bye! Thanks for visiting");
            }
            static void Main(string[] args)
            {
                Messages.Hello();
                Messages.Waiting();
                Messages.Bye();
            }

        */

        /*
        static void Main(string[] args)
        {
            // object = An instance of a class
            //          A class can be used as a blueprint to create objects(OOP)
            //          objects can have fields & methods (characteristics & actions)

            Human human1 = new Human();
            Human human2 = new Human();

            human1.name = "Rick";
            human1.age = 65;

            human2.name = "Morty";
            human2.age = 16;

            human1.Eat();
            human1.Sleep()


            human2.Eat();
            human2.Sleep();

            Console.ReadKey();
        }



        class Human
        {
        public string name;
        public int age;

        public void Eat()
        {
        Console.WriteLine(name +) "is eating");
        }
        public void Sleep()
        {
        Console.WriteLine(name + " is eating");
        }
        }
        */

        /*

        static void Main(string[] args)
            {
                // constructor = A special method in a class
                //              Same name as the class name
                //              Can be used to assign arguments to fields when
                //              creating an object

                Car car1 = new Car("Ford","Mustang",2022, "red");
                Car car2 = new Car("Chevy","Corvette", 2021, "blue");


                Console.ReadKey();

            }
        class Car
            {
                string make;
                string model;
                int year;
                string color;

                public Car(string make, string model, int year, string color)
                {
                    this.make = make;
                        this.model = model;
                        this.year = year;
                        this.color = color; 
                }

                public void Drive()
                {
                    Console.WriteLine("You drive the " + make + " " + model);
                }
            }
        */

        /*
           static void Main(string[] args)
            {
                // static = modifier to declare a static member, which belongs to the class itself
                //          rather than to any specific object

                Car car 1 = new Car("Mustang");
                Car car2 = new Car("Corvette");
                Car car3 = new Car("Lambo");

                Console.WriteLine(Car.numberOfCars);

                Car.StartRace();


                Console.ReadKey();
            }
         static class Car
            {
                String model;
                public static int numberOfCars;

                public Car(String model)
                {
                    this.model = model;
                    numberOfCars++;
                }
            }
            public static void StartRace()
            {
                Console.WriteLine("The race has begun!");

        */
        /*
            static void Main(string[] args)
            {
                // overloaded constructors = technique to create multiple constructors,
                //                            with a different set of parameters.
                //                            name + parameters = signature

                Pizza pizza = new Pizza("stuffed crust", "red sauce", "mozzarella");`



                Console.ReadKey();
            }
            class Pizza
            {
                String bread;
                String sauce; 
                String cheese;
                String topping;

                public Pizza(String bread, String sauce, String cheese, String topping)
                {
                    this.bread = bread;
                    this.sauce = sauce;
                    this.cheese = cheese;
                    this.topping = topping;
                }
            }

            }
        */


        /*
            static void Main(string[] args)
            {
                // inheritance = 1 or more child classes recieving fields, methods, etc. from a common parent


                Car car = new Car();
                Bicycle bicycle = new Bicycle();
                Boat boat = new Boat();

                Console.WriteLine(car.speed);
                Console.WriteLine(car.wheels);
                car.go();


                Console.WriteLine(bicycle.speed);
                Console.WriteLine(bicycle.wheels);
                bicycle.go();


                Console.WriteLine(boat.speed);
                Console.WriteLine(boat.wheels);
                boat.go();


                Console.ReadKey();

            }
            class Vehicle
            {
                public int speed = 0;


                public void go()
                {
                    Console.WriteLine("This vehicle is moving");
                }

            }
            class Car : Vehicle
            {
                public int wheels = 4;
            }
            class Bicycle : Vehicle
            {
                public int wheels = 2;
            }
            class Boat : Vehicle
            {
                public int wheels = 6;

            }

        */


        /*
            static void Main(string[] args)
            {
                    // abstract classes = modifier that indicates missing components or incomplete implementation

                    Car[] garage = new Car[3];


                    Car car1 = new Car("Mustang");
                    Car car2 = new Car("Corvette");
                    Car car3 = new Car("Lambo");

                    garage[0] = car1;
                    garage[1] = car2;
                    garage[2] = car3;

                    Car[] garage = { new Car("Mustang"), new Car("Corvette"), new Car("Lambo") };

                    foreach (Car car in garage)
                    {
                        Console.WriteLine(car.model);
                    }


            class Car
                {
                    public string model;

                    public Car(string model)
                    {
                        this.model = model;
                    }
                }
                Console.ReadKey();
            }  

        */


        /*
                static void Main(string[] args)
                {

                    Car car1 = new Car("Mustang", "red");

                    Car car2 = Copy(car1);
                    ChangeColor(car1, "silver");

                    Console.WriteLine(car1.color + " " + car1.model);

                    Console.ReadKey();
                }

                public static void ChangeColor(Car car, string color)
                {
                    car.color = color; 
                }
                public static Car Copy(Car car)
                {
                    return new Car(car.model, car.color);
                }

                class Car
                {
                    public string model;
                    public string color;

                    public Car(string model, string color)
                    {
                        this.model = model;
                        this.color = color; 
                    }
                }

        */

        /*
                static void Main(string[] args)
                {

                    // method overriding = provides a new version of a method inherited from a parent class
                    //                     inherited method must be: abstract, virtual, or already overriden
                    //                     Used with ToString(), polymorphism

                    Dog dog = new Dog();
                    Cat cat = new Cat();

                    dog.Speak();
                    cat.Speak();



                    Console.ReadKey();
                }
                class Animal
                {
                    public virtual void Speak()
                    {
                        Console.WriteLine("The animal goes *brrr*");
                    }
                }
                class Dog : Animal
                {
                    public override void Speak()
                    {
                        Console.WriteLine("The dog goes *woof*");
                    }
                }
                class Cat : Animal
                {
                    public override void Speak()
                    {
                        Console.WriteLine("The cat goes *meow*")
                    }
                }

        */


        /*
                static void Main(string[] args) 
                {
                    //ToString() = converts an object to its string representation so that it is suitable for display


                    Car car = new Car("Chevy", "Corvette", 2022, "blue");

                    Console.WriteLine(car);

                    Console.ReadKey();
                }
                class Car
                {
                    string make;
                    string model
                    int year;
                    string color;

                    public Car(string make, string model, int year, string color)
                    {
                        this.make = make;
                        this.model = model;
                        this.year = year;
                        this.color = color;
                    }
                    public override ToString();
                    {

                        return "This is a " + make " " + model;
                    }
                }
        */


        /*
                static void Main(string[] args)
                {

                    // polymorphism = Greek word that means to "have many forms"
                    //                Objects can be identified by more than one type
                    //                Ex. A Dog is also: Canine, Animal, Organism

                    Car car = new Car();
                    Bicycle bicycle = new Bicycle();
                    Boat boat = new Boat();

                    Vehicle[] vehicles = { car, bicycle, boat };

                    foreach (Vehicle vehicle in vehicles)
                    {
                        vehicle.Go();
                    }

                    Console.ReadKey();
                }
                class Vehicle
                {
                    public virtual void Go()
                    {

                    }
                }
                class Car: Vehicle 
                {
                    public override void Go()
                    {
                        Console.WriteLine("The car is moving!");
                    }
                }
                class Bicycle : Vehicle
                {
                    public override void Go()
                    {
                        Console.WriteLine("The bicycle is moving!");
                    }
                }
                class Boat : Vehicle
                {
                    public override void Go()
                    {
                        Console.WriteLine("The boat is moving!");
                    }

                }
        *
        */


        /*
                static oid Main(string[] args)
                {
                    // interface = defines a "contract" that all the classes inheriting from should follow

                    //              An interface declares "what a class should have"
                    //              An inheriting class defines "how it should do it"

                    //              Benegfit = security + multiple inheritance + "plug-and-play"


                    Rabbit rabbit = new Rabbit();
                    Hawk hawk = new Hawk();
                    Fish fish = new Fish();

                    rabbit.Flee();
                    hawk.Hunt();
                    fish.Flee();
                    fish.Hunt();


                    Console.ReadKey();
                }
                interface IPrey
                {
                    void Flee();
                }
                interface IPredator
                {
                    void Hunt();      
                }
                class Rabbit : IPrey
                {
                    public void Flee()
                    {
                        Console.WriteLine("The rabbit runs away!");
                    }
                }
                class Hawk : IPredator
                {
                    public void Hunt()
                    {
                        Console.WriteLine("The hawk is searching for food!");
                    }
                }
                class Fish : IPrey, IPredator
                {
                    public void Flee()
                    {
                        Console.WriteLine("The fish swims away!");
                    }
                    public void Hunt()
                    {
                        Console.WriteLine("The fish is searching for smaller fish!");
                    }
                }


        */


        /*
                static void Main(string[] args) 
                {

                    // List = data structure that represents a listo f objects that can be accessed by index.
                    //        Similar to array, but can dynamically increase/decrease in size
                    //        using System.Collections.Generic;

                    List<string> food = new List<string>();

                    food.Add("fries");
                    food.Add("pizza");
                    food.Add("hamburger");
                    food.Add("hotdog");
                    food.Add("fries");

                    //food.Remove("fries");
                    //food.Insert(0, "sushi");
                    //Console.WriteLine(food.Count);
                    //Console.WriteLine(food.IndexOf("pizza"));
                    //Console.WriteLine(food.LastIndexOf("fries")); ;
                    //Console.WriteLine(food.Contains("pizza"));
                    //food.Sort();
                    //food.Reverse();
                    //food.Clear();
                    String[] foodArray = food.ToArray();

                    foreach (string item in foodArray)
                    {
                        Console.WriteLine(item);
                    }
                    Console.ReadKey();
                }

        */


        /*
                static void Main(string[] args)
                {
                    List<Player> players = new List<Player>();

                    Player player1 = new Player("Chad");
                    Player player2 = new Player("Steve");
                    Player player3 = new Player("Karen");

                    players.Add(new Player("Chad");
                    players.Add(new Player("Steve");
                    players.Add(new Player("Karen");

                    foreach (Player player in players)
                    {
                        Console.WriteLine(player);
                    }


                    Console.ReadKey();
                }
                class Player
                {
                    public string username;

                    public Player(string username)
                    {
                        this.username = username;
                    }
                    public override string ToString()
                    {
                        return username;
                    }
                }

        */


        /*
                static void Main(string[] args)
                {
                    // getters & setters = add security to fields by encapsulation
                    //                     They're accessors found within properties

                    // properties = combine aspects of both fields and methods (share name with a field)
                    // get accessor = used to return the property value
                    // set accessor = used to assign a new value
                    // value keyword = defines the value being assigned by the set (parameter)

                    Car car = new Car(400);

                    car.speed = 1000000000;

                    Console.WriteLine(car.Speed);

                    Console.ReadyKey();
                }
                class Car
                {
                    private int speed;

                    public Car(int speed)
                    {
                        Speed = speed;
                    }
                    public int Speed
                    {
                        get { return speed } // read
                        set                  // writable
                        {
                            if(value > 500)
                            {
                                speed = 500;
                            }
                            else 
                            {
                                speed = value;
                            }

                        }
                    }
                }
        */

        /*
                static void Main(string[] args)
                {
                    // Auto-Implemented properties =  shortcut when no additional logic is required in the property
                    //                                you do not have to define a field for a property,
                    //                                you only have to write get; and/or set; inside the property                             

                    Car car = new Car("Porsche");

                    Console.WriteLine(car.Model);

                    Console.ReadKey();
                }
            }

            class Car
                     {
                public String Model { get; set; }

                public Car(String model)
                {
                    this.Model = model;
                }
                    }
        */

        /*
                static void Main(string[] args)
                {
                    // enums = special "class" that contains a set of named integer constants.
                    //         Use enums when you have values that you know will not change,
                    //         To get the integer value from an item, you must explicitly convert to an int

                    //         name = integer

                    //Console.WriteLine(Planets.Mercury + " is planet #" + (int)Planets.Mercury);
                    //Console.WriteLine(Planets.Pluto + " is planet #" + (int)Planets.Pluto);

                    String name = PlanetRadius.Earth.ToString();
                    int radius = (int)PlanetRadius.Earth;
                    double volume = Volume(PlanetRadius.Earth);

                    Console.WriteLine("planet: " + name);
                    Console.WriteLine("radius: " + radius + "km");
                    Console.WriteLine("volume: " + volume + "km^3");

                    Console.ReadKey();
                }
                public static double Volume(PlanetRadius radius)
                {
                    double volume = (4.0 / 3.0) * Math.PI * Math.Pow((int)radius, 3);
                    return volume;
                }
            }
            enum Planets
            {
                Mercury = 1,
                Venus = 2,
                Earth = 3,
                Mars = 4,
                Jupiter = 5,
                Saturn = 6,
                Uranus = 7,
                Neptune = 8,
                Pluto = 9
            }

            enum PlanetRadius
            {
                Mercury = 2439,
                Venus = 6051,
                Earth = 6371,
                Mars = 3389,
                Jupiter = 69911,
                Saturn = 58232,
                Uranus = 25362,
                Neptune = 24622,
                Pluto = 1188
            }

        */


/*
        static void Main(string[] args)
        {
            // generic = "not specific to a particular data type"
            //            add <T> to: classes, methods, fields, etc.
            //            allows for code reusability for different data types

            int[] intArray = { 1, 2, 3 };
            double[] doubleArray = { 1.0, 2.0, 3.0 };
            string[] stringArray = { "1", "2", "3" };

            displayElements(intArray);
            displayElements(doubleArray);
            displayElements(stringArray);

            Console.ReadKey();
        }
        public static void displayElements<Thing>(Thing[] array)
        {
            foreach (Thing item in array)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

*/


        static void Main(string[] args)
        {
            // thread = an execution path of a program
            //          We can use multiple threads to perform,
            //          different tasks of our program at the same time
            //          Current thread running is "main" thread
            //          using System.Threading;

            Thread mainThread = Thread.CurrentThread;
            mainThread.Name = "Main Thread";
            // Console.WriteLine(mainThread.Name);

            Thread thread1 = new Thread(() => CountDown("Timer #1"));
            Thread thread2 = new Thread(() => CountUp("Timer #2 ");
            thread1.Start();
            thread2.Start();

            CountDown();
            CountUp();

            Console.WriteLine(mainThread.Name + " is complete!");

            Console.ReadKey();
        }
        public static void CountDown(string name)
        {
            for(int i = 10; i >= 0; i--)
            {
                Console.WriteLine("Timer #1 : " + i + " seconds");
                Thread.Sleep(1000);
            }
            Console.WriteLine("Timer #1 is complete!");
        }
        public static void CountUp(string name)
        {
            for (int i = 0; i <= 10; i--;){
                Console.WriteLine("Timer #1 : " + i + "seconds");
            }
            Console.WriteLine("Timer #2 is complete!");
        }
    }
}