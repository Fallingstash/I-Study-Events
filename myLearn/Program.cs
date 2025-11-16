using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Dynamic;
using System.Threading.Tasks;

class Program {
  static void Main() {
    var streamer = new Streamer();

    var follower = new Follower(streamer, "John");
    var viewer = new Viewer(streamer, "Alex");

    var followers = new List<Follower>();
    var viewers = new List<Viewer>();

    followers.Add(follower);
    viewers.Add(viewer);

    var moderator = new ChatModerator(streamer, viewers, followers);

    streamer.NotifyFolowwers();
    streamer.Start();
    streamer.SendMessage("Всем привет! Сегодня будет жара");

    follower.SendMessage("Вау! Ждал этого стрима!");
    viewer.SendMessage("В первые на твоём канале... Интересно посмотреть");

    streamer.End();
  }
}

class StreamEventArgs : EventArgs {
  public StreamEventArgs(string title, DateTime date) {
    TitleOfTheGame = title;
    Date = date;
  }

  public string TitleOfTheGame { get; set; }
  public DateTime Date {  get; set; }
}

class ChatMessageEventArgs : EventArgs {
  public ChatMessageEventArgs(string author, string msg, DateTime date) {
    Author = author;
    Message = msg;
    Date = date;
  }

  public string Author { get; set; }
  public string Message { get; set; }

  public DateTime Date { get; set; }

}

class FollowerNotifyEventArgs : EventArgs {
  public FollowerNotifyEventArgs(string title, string msg) {
    TitleOfTheGame = title;
    SecretMessage = msg;
  }

  public string SecretMessage {  get; set; }

  public string TitleOfTheGame { get; set; }
}

class Streamer {
  public event EventHandler<FollowerNotifyEventArgs> FollowerNotify;
  public event EventHandler<StreamEventArgs> StartStream;
  public event EventHandler<StreamEventArgs> EndStream;
  public event EventHandler<ChatMessageEventArgs> NewMessage;


  public void Start() {
    Console.WriteLine("Начинаю стрим!!!");
    StartStream?.Invoke(this, new StreamEventArgs("Dota 2", DateTime.Now));
  }

  public void End() {
    Console.WriteLine("Конец стрима.");
    EndStream?.Invoke(this, new StreamEventArgs("Dota 2", DateTime.Now));
  }

  public void NotifyFolowwers() {
    FollowerNotify?.Invoke(this, new FollowerNotifyEventArgs("Dota 2", "Сегодня на стрим будет розыгрыш! Заходите в самом начале и сможете выйграть айфон!!!"));
  }

  public void SendMessage(string msg) {
    Console.WriteLine($"Чат: {msg}");
    NewMessage?.Invoke(this, new ChatMessageEventArgs("Streamer", msg, DateTime.Now));
  }
}

class Viewer {
  public string Name { get; set; }

  public event EventHandler<ChatMessageEventArgs> NewMessage;

  public Viewer(Streamer streamer, string name) {
    streamer.StartStream += RecieveStart;
    streamer.EndStream += RecieveEnd;
    Name = name;
  }

  public void RecieveStart(object sender, StreamEventArgs e) {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"{Name} Получил уведомление о начале стрима по игре {e.TitleOfTheGame}");
    Console.ResetColor();
  }

  public void RecieveEnd(object sender, StreamEventArgs e) {
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"{Name} Получил уведомление о конце  стрима по игре {e.TitleOfTheGame}");
    Console.ResetColor();
  }

  public void SendMessage(string msg) {
    Console.WriteLine($"Чат {msg}");
    NewMessage?.Invoke(this, new ChatMessageEventArgs(Name, msg, DateTime.Now));
  }
}

class ChatModerator {
  public ChatModerator(Streamer streamer, List<Viewer> viewers, List<Follower> followers) {
    streamer.NewMessage += RecieveMessage;

    foreach (var viewer in viewers) {
      viewer.NewMessage += RecieveMessage;
    }

    foreach (var follower in followers) {
      follower.NewMessage += RecieveMessage;
    }
  }

  public void RecieveMessage(object sender, ChatMessageEventArgs e) {
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"Получил сообщение от {e.Author} с тестом {e.Message} в {e.Date}");
    Console.ResetColor();
  }
}

class Follower {
  public Follower(Streamer streamer, string name) {
    streamer.FollowerNotify += RecieveSecretMessage;
    streamer.StartStream += RecieveStart;
    streamer.EndStream += RecieveEnd;

    Name = name;
  }

  public event EventHandler<ChatMessageEventArgs> NewMessage;
  public string Name { get; set; }


  public void RecieveSecretMessage(object sender, FollowerNotifyEventArgs e) {
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine($"{Name} Получил секретное сообщение {e.SecretMessage}, стрим по игре {e.TitleOfTheGame}");
    Console.ResetColor();
  }

  public void SendMessage(string msg) {
    Console.WriteLine($"Чат {msg}");
    NewMessage?.Invoke(this, new ChatMessageEventArgs(Name, msg, DateTime.Now));
  }

  public void RecieveStart(object sender, StreamEventArgs e) {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"{Name} Получил уведомление о начале стрима по игре {e.TitleOfTheGame}");
    Console.ResetColor();
  }

  public void RecieveEnd(object sender, StreamEventArgs e) {
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"{Name} Получил уведомление о конце  стрима по игре {e.TitleOfTheGame}");
    Console.ResetColor();
  }
}

