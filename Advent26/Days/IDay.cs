using System;

namespace Advent26.Days;

public interface IDay
{
    Task<string> RunAsync();
}
