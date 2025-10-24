using System;
using System.Collections.Generic;
using System.Linq;


namespace DesignPatterns.Module07
{
    #region ======= Command Pattern =======

    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public class Light
    {
        public string Location { get; }
        public bool IsOn { get; private set; }
        public Light(string location) => Location = location;
        public void On()
        {
            IsOn = true;
            Console.WriteLine($"[Light] {Location} light is ON.");
        }
        public void Off()
        {
            IsOn = false;
            Console.WriteLine($"[Light] {Location} light is OFF.");
        }
    }

    public class Door
    {
        public string Name { get; }
        public bool IsOpen { get; private set; }
        public Door(string name) => Name = name;
        public void Open()
        {
            IsOpen = true;
            Console.WriteLine($"[Door] {Name} is OPEN.");
        }
        public void Close()
        {
            IsOpen = false;
            Console.WriteLine($"[Door] {Name} is CLOSED.");
        }
    }

    public class Thermostat
    {
        public int Temperature { get; private set; }
        public Thermostat(int initial) => Temperature = initial;
        public void Increase(int delta = 1)
        {
            Temperature += delta;
            Console.WriteLine($"[Thermostat] Temperature increased to {Temperature}°C.");
        }
        public void Decrease(int delta = 1)
        {
            Temperature -= delta;
            Console.WriteLine($"[Thermostat] Temperature decreased to {Temperature}°C.");
        }
    }

    public class LightOnCommand : ICommand
    {
        private readonly Light _light;
        public LightOnCommand(Light light) => _light = light;
        public void Execute() => _light.On();
        public void Undo() => _light.Off();
    }

    public class LightOffCommand : ICommand
    {
        private readonly Light _light;
        public LightOffCommand(Light light) => _light = light;
        public void Execute() => _light.Off();
        public void Undo() => _light.On();
    }

    public class DoorOpenCommand : ICommand
    {
        private readonly Door _door;
        public DoorOpenCommand(Door door) => _door = door;
        public void Execute() => _door.Open();
        public void Undo() => _door.Close();
    }

    public class DoorCloseCommand : ICommand
    {
        private readonly Door _door;
        public DoorCloseCommand(Door door) => _door = door;
        public void Execute() => _door.Close();
        public void Undo() => _door.Open();
    }

    public class TempUpCommand : ICommand
    {
        private readonly Thermostat _t;
        private readonly int _delta;
        public TempUpCommand(Thermostat t, int delta = 1) { _t = t; _delta = delta; }
        public void Execute() => _t.Increase(_delta);
        public void Undo() => _t.Decrease(_delta);
    }

    public class TempDownCommand : ICommand
    {
        private readonly Thermostat _t;
        private readonly int _delta;
        public TempDownCommand(Thermostat t, int delta = 1) { _t = t; _delta = delta; }
        public void Execute() => _t.Decrease(_delta);
        public void Undo() => _t.Increase(_delta);
    }

    public class TV
    {
        public bool IsOn { get; private set; }
        public void TurnOn() { IsOn = true; Console.WriteLine("[TV] TV is ON."); }
        public void TurnOff() { IsOn = false; Console.WriteLine("[TV] TV is OFF."); }
    }
    public class TVOnCommand : ICommand
    {
        private readonly TV _tv; public TVOnCommand(TV tv) => _tv = tv;
        public void Execute() => _tv.TurnOn();
        public void Undo() => _tv.TurnOff();
    }
    public class TVOffCommand : ICommand
    {
        private readonly TV _tv; public TVOffCommand(TV tv) => _tv = tv;
        public void Execute() => _tv.TurnOff();
        public void Undo() => _tv.TurnOn();
    }

    public class Alarm
    {
        public bool Armed { get; private set; }
        public void Arm() { Armed = true; Console.WriteLine("[Alarm] Alarm ARMED."); }
        public void Disarm() { Armed = false; Console.WriteLine("[Alarm] Alarm DISARMED."); }
    }
    public class ArmAlarmCommand : ICommand
    {
        private readonly Alarm _a; public ArmAlarmCommand(Alarm a) => _a = a;
        public void Execute() => _a.Arm();
        public void Undo() => _a.Disarm();
    }
    public class DisarmAlarmCommand : ICommand
    {
        private readonly Alarm _a; public DisarmAlarmCommand(Alarm a) => _a = a;
        public void Execute() => _a.Disarm();
        public void Undo() => _a.Arm();
    }

    public class RemoteControl
    {
        private readonly Stack<ICommand> _history = new Stack<ICommand>();
        private readonly int _maxHistory;
        public RemoteControl(int maxHistory = 10) { _maxHistory = Math.Max(1, maxHistory); }

        public void Press(ICommand command)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            command.Execute();
            _history.Push(command);
            while (_history.Count > _maxHistory)
                _history.TrimExcess();
            if (_history.Count > _maxHistory)
            {
                var arr = _history.Reverse().ToArray();
                var trimmed = arr.Skip(arr.Length - _maxHistory).ToArray();
                _history.Clear();
                foreach (var c in trimmed.Reverse()) _history.Push(c);
            }
        }

        public void UndoLast()
        {
            if (_history.Count == 0)
            {
                Console.WriteLine("[RemoteControl] Нет команд для отмены.");
                return;
            }
            var cmd = _history.Pop();
            try
            {
                cmd.Undo();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RemoteControl] Ошибка при отмене: {ex.Message}");
            }
        }

        public void UndoLast(int n)
        {
            if (n <= 0) { Console.WriteLine("[RemoteControl] Неверное значение n для отмены."); return; }
            for (int i = 0; i < n; i++) UndoLast();
        }
    }

    #endregion

    #region ======= Template Method =======

    public abstract class Beverage
    {
        public void PrepareRecipe()
        {
            BoilWater();
            Brew();
            PourInCup();
            if (CustomerWantsCondiments())
            {
                AddCondiments();
            }
            Finish();
        }

        protected void BoilWater() => Console.WriteLine("Boiling water...");
        protected abstract void Brew();
        protected void PourInCup() => Console.WriteLine("Pouring into cup...");
        protected abstract void AddCondiments();

        protected virtual bool CustomerWantsCondiments() => true;

        protected virtual void Finish() => Console.WriteLine("Your drink is ready!\n");
    }

    public class Tea : Beverage
    {
        protected override void Brew() => Console.WriteLine("Steeping the tea...");
        protected override void AddCondiments() => Console.WriteLine("Adding lemon...");
    }

    public class Coffee : Beverage
    {
        protected override void Brew() => Console.WriteLine("Brewing the coffee through filter...");
        protected override void AddCondiments() => Console.WriteLine("Adding sugar and milk...");

        private readonly Func<string> _inputProvider;
        public Coffee(Func<string> inputProvider = null)
        {
            _inputProvider = inputProvider ?? (() => Console.ReadLine());
        }

        protected override bool CustomerWantsCondiments()
        {
            Console.Write("Do you want condiments (y/n)? ");
            string answer;
            try
            {
                answer = _inputProvider()?.Trim().ToLower() ?? "n";
            }
            catch
            {
                answer = "n";
            }
            return answer == "y" || answer == "yes";
        }
    }

    #endregion

    #region ======= Mediator Pattern =======

    public interface IMediator
    {
        void Register(User user);
        void SendMessage(string fromUser, string message);
        void SendPrivateMessage(string fromUser, string toUser, string message);
        void Remove(User user);
    }

    public class ChatRoom : IMediator
    {
        private readonly Dictionary<string, User> _users = new Dictionary<string, User>();
        public void Register(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            if (_users.ContainsKey(user.Name))
            {
                Console.WriteLine($"[ChatRoom] User with name {user.Name} already registered.");
                return;
            }
            _users[user.Name] = user;
            user.SetMediator(this);
            Console.WriteLine($"[ChatRoom] {user.Name} joined the chat.");
        }

        public void Remove(User user)
        {
            if (user == null) return;
            if (_users.Remove(user.Name)) Console.WriteLine($"[ChatRoom] {user.Name} left the chat.");
        }

        public void SendMessage(string fromUser, string message)
        {
            if (!_users.ContainsKey(fromUser))
            {
                Console.WriteLine("[ChatRoom] Нельзя отправить сообщение — отправитель не в чате.");
                return;
            }
            foreach (var kv in _users)
            {
                if (kv.Key == fromUser) continue;
                kv.Value.Receive(fromUser, message);
            }
        }

        public void SendPrivateMessage(string fromUser, string toUser, string message)
        {
            if (!_users.ContainsKey(fromUser)) { Console.WriteLine("[ChatRoom] Sender not registered."); return; }
            if (!_users.ContainsKey(toUser)) { Console.WriteLine("[ChatRoom] Recipient not found."); return; }
            _users[toUser].Receive(fromUser + " (private)", message);
        }
    }

    public class User
    {
        public string Name { get; }
        private IMediator _mediator;
        public User(string name) => Name = name;
        public void SetMediator(IMediator mediator) => _mediator = mediator;
        public void Send(string message)
        {
            if (_mediator == null) { Console.WriteLine("[User] You must join a chat room first."); return; }
            _mediator.SendMessage(Name, message);
        }
        public void SendPrivate(string toUser, string message)
        {
            if (_mediator == null) { Console.WriteLine("[User] You must join a chat room first."); return; }
            _mediator.SendPrivateMessage(Name, toUser, message);
        }
        public void Receive(string from, string message) => Console.WriteLine($"[{Name}] Received from {from}: {message}");
    }

    #endregion

    
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Command Pattern Demo ===\n");
            CommandDemo();

            Console.WriteLine("=== Template Method Demo ===\n");
            TemplateMethodDemo();

            Console.WriteLine("=== Mediator Pattern Demo ===\n");
            MediatorDemo();

            Console.WriteLine("=== Self-check Answers ===\n");
            PrintSelfCheckAnswers();
        }

        static void CommandDemo()
        {
            var livingLight = new Light("Living Room");
            var frontDoor = new Door("Front Door");
            var thermostat = new Thermostat(22);
            var tv = new TV();
            var alarm = new Alarm();

            var remote = new RemoteControl(maxHistory: 5);

            var lightOn = new LightOnCommand(livingLight);
            var lightOff = new LightOffCommand(livingLight);
            var doorOpen = new DoorOpenCommand(frontDoor);
            var doorClose = new DoorCloseCommand(frontDoor);
            var tempUp = new TempUpCommand(thermostat, 2);
            var tempDown = new TempDownCommand(thermostat, 1);
            var tvOn = new TVOnCommand(tv);
            var tvOff = new TVOffCommand(tv);
            var arm = new ArmAlarmCommand(alarm);
            var disarm = new DisarmAlarmCommand(alarm);

            remote.Press(lightOn);
            remote.Press(doorOpen);
            remote.Press(tempUp);
            remote.Press(tvOn);
            remote.Press(arm);

            Console.WriteLine("-- Undo last 2 --");
            remote.UndoLast(2);

            Console.WriteLine("-- Undo all until empty --");
            for (int i = 0; i < 10; i++) remote.UndoLast();

            try
            {
                remote.Press(null);
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine($"Caught expected exception: {e.Message}");
            }

            Console.WriteLine();
        }

        static void TemplateMethodDemo()
        {
            var tea = new Tea();
            Console.WriteLine("Preparing tea:");
            tea.PrepareRecipe();

            var coffee = new Coffee(inputProvider: () => "n");
            Console.WriteLine("Preparing coffee (user says 'n' to condiments):");
            coffee.PrepareRecipe();

            var coffee2 = new Coffee(inputProvider: () => "y");
            Console.WriteLine("Preparing coffee (user says 'y' to condiments):");
            coffee2.PrepareRecipe();

            Console.WriteLine();
        }

        static void MediatorDemo()
        {
            var chat = new ChatRoom();
            var alice = new User("Alice");
            var bob = new User("Bob");
            var carol = new User("Carol");

            chat.Register(alice);
            chat.Register(bob);
            chat.Register(carol);

            alice.Send("Hello everyone!");
            bob.Send("Hi Alice!");

            carol.SendPrivate("Alice", "Hey Alice, can you help me later?");

            var dave = new User("Dave");
            dave.Send("Am I in? Should fail.");

            chat.Remove(bob);
            alice.Send("Bob left? Anyone?");

            Console.WriteLine();
        }

        static void PrintSelfCheckAnswers()
        {
            Console.WriteLine("Command Pattern:\n");
            Console.WriteLine("1) Преимущества использования паттерна 'Команда':");
            Console.WriteLine("   - Инкапсуляция вызовов как объектов (позволяет откладывать, логировать, отменять операции).");
            Console.WriteLine("   - Разделение отправителя и получателя (Invoker не знает деталей Receiver).");
            Console.WriteLine("   - Упрощение добавления новых команд без изменения Invoker/Receiver.");

            Console.WriteLine("\n2) Как добавить новые команды без изменения существующего кода:");
            Console.WriteLine("   - Реализовать новый класс, реализующий ICommand, и использовать его в Invoker.");

            Console.WriteLine("\n3) Отличие 'Команда' от прямого вызова методов:");
            Console.WriteLine("   - Команда инкапсулирует операцию как объект (состояние, метод Undo и т.д.), тогда как прямой вызов просто вызывает метод без возможности гибкой отмены или хранения в истории.");

            Console.WriteLine("\nTemplate Method Pattern:\n");
            Console.WriteLine("1) Преимущества:\n   - Определяет общий алгоритм в одном месте, уменьшая дублирование кода; подклассы переопределяют шаги.");
            Console.WriteLine("2) Как добавить новый напиток: создать подкласс Beverage и реализовать Brew и AddCondiments (и опционально hook).");
            Console.WriteLine("3) Hook vs abstract method: hook даёт опциональное поведение с дефолтной реализацией; abstract требует обязательной реализации в подклассах.");

            Console.WriteLine("\nMediator Pattern:\n");
            Console.WriteLine("1) Преимущества:\n   - Снижает связность между компонентами, центральная точка общения (управление сложными взаимодействиями).");
            Console.WriteLine("2) Добавление новых типов участников: создать новый подкласс User (например, Admin) и зарегистрировать без изменения ChatRoom.");
            Console.WriteLine("3) Изменить посредника для групп/личных сообщений: расширить IMediator методами SendToGroup, CreateGroup, и логикой доставки.");

            Console.WriteLine();
        }
    }
}
