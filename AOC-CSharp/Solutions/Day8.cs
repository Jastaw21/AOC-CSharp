namespace _2020.Solutions;

public enum InstructionType
{
    Nop,
    Jmp,
    Acc
}

public readonly struct Instruction
{
    public Instruction(string fullString)
    {
        var instructionTypeParsed = fullString[..3];
        var sign = fullString[4];
        var value = fullString[5..];

        InstructionType = instructionTypeParsed switch
        {
            "acc" => InstructionType.Acc,
            "jmp" => InstructionType.Jmp,
            "nop" => InstructionType.Nop,
            _ => InstructionType
        };

        InstructionValue = int.Parse(value) * (sign == '+' ? 1 : -1);
        
    }

    public InstructionType InstructionType { get; }
    public int InstructionValue { get; }

    public override int GetHashCode()
    {
        var hash = InstructionType switch
        {
            InstructionType.Nop => 1000,
            InstructionType.Acc => 2000,
            InstructionType.Jmp => 3000,
            _ => 0
        };

        return hash + InstructionValue;
    }
}

public class Computer
{
    private int _stackPointer = 0;
    public int _accumulatorValue { get; private set; } = 0;
    private HashSet<int> _executedInstructions = [];

    private void ExecuteInstruction(Instruction instruction)
    {
        switch (instruction.InstructionType)
        {
            case InstructionType.Nop:
                _stackPointer++;
                return;
            case InstructionType.Jmp:
                _stackPointer += instruction.InstructionValue;
                break;
            case InstructionType.Acc:
                _accumulatorValue += instruction.InstructionValue;
                _stackPointer++;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public bool ExecuteProgram(List<string> program)
    {
        // reset
        _executedInstructions.Clear();
        _stackPointer = 0;
        _accumulatorValue = 0;
        var loopedOrBurst = false;

        while (!loopedOrBurst && _stackPointer < program.Count)
        {
            if (_stackPointer >= program.Count)
            {
                loopedOrBurst = true;
                break;
            }
            var newInstruction = new Instruction(program[_stackPointer]);
            if (!_executedInstructions.Add(_stackPointer))
            {
                loopedOrBurst = true;
                break;
            }

            ExecuteInstruction(newInstruction);
        }

        return !loopedOrBurst;
    }
}

public class Day8() : Solution("8")
{
    protected override long Part1()
    {
        Computer computer = new Computer();
        computer.ExecuteProgram(data.RawData);
        return computer._accumulatorValue;
    }

    protected override long Part2()
    {
        var jmps = data.RawData.FindAll(line => line[..3] == "jmp");
        var nops = data.RawData.FindAll(line => line[..3] == "nop");

        Computer computer = new Computer();
        
        for (int line = 0; line < data.Lines(); line++)
        {
            var instructionType = data.RawData[line][..3];
            var originalInstruction = data.RawData[line];

            if (instructionType == "jmp")
            {
                // replace the instruction
                data.RawData[line] = "nop" + data.RawData[line][3..];
                
                // try and execute the program
                bool success = computer.ExecuteProgram(data.RawData);
                
                // restore the instruction
                data.RawData[line] = originalInstruction;

                if (success)
                {
                    return computer._accumulatorValue;
                }
            }
            
            if (instructionType == "nop")
            {
                // replace the instruction
                data.RawData[line] = "jmp" + data.RawData[line][3..];
                
                // try and execute the program
                bool success = computer.ExecuteProgram(data.RawData);
                
                // restore the instruction
                data.RawData[line] = originalInstruction;

                if (success)
                {
                    return computer._accumulatorValue;
                }
            }
        }
        return base.Part2();
    }
}