using System.Buffers;
using System.Text;
using FluentValidation;
using StepByStepCoding.Application.DTOs.Realtime;

namespace StepByStepCoding.Application.Services;

public static class CodeEditApplicator
{
    public static string Apply(string content, IReadOnlyList<CodeChangeSet> sets)
    {
        foreach (var set in sets)
        {
            // All ranges in one event refer to the same document. Later events depend on its result.
            var edits = set.Changes.OrderByDescending(change => change.RangeOffset).ToArray();
            Validate(content, edits);

            // Build one result for the whole event instead of copying the file for each edit.
            var result = new StringBuilder(content.Length);
            var offset = 0;

            for (var i = edits.Length - 1; i >= 0; i--)
            {
                var edit = edits[i];
                result.Append(content, offset, edit.RangeOffset - offset);
                result.Append(edit.Text);
                offset = edit.RangeOffset + edit.RangeLength;
            }

            content = result.Append(content, offset, content.Length - offset).ToString();
        }

        return content;
    }

    private static void Validate(string content, CodeEdit[] edits)
    {
        var errors = new List<string>();
        var previousStart = content.Length + 1;
        long length = content.Length;

        foreach (var edit in edits)
        {
            var start = edit.RangeOffset;
            var end = (long)start + edit.RangeLength;

            if (edit.Text is null || !ValidText(edit.Text))
                errors.Add($"Invalid UTF-16 text at offset {start}.");

            if (start < 0 || edit.RangeLength < 0 || end > content.Length ||
                !Boundary(content, start) || !Boundary(content, (int)end))
            {
                errors.Add($"Invalid code edit range at offset {start}.");
                continue;
            }

            if (end > previousStart || start == previousStart)
                errors.Add($"Overlapping code edits at offset {start}.");

            previousStart = start;
            length += (edit.Text?.Length ?? 0) - edit.RangeLength;
        }

        if (length > 100000)
            errors.Add("File content must not exceed 100000 characters.");

        if (errors.Count > 0)
            throw new ValidationException(string.Join(" ", errors));
    }

    private static bool Boundary(string content, int offset)
    {
        return offset == 0 || offset == content.Length
            || !(char.IsHighSurrogate(content[offset - 1]) && char.IsLowSurrogate(content[offset]));
    }

    private static bool ValidText(string text)
    {
        var remaining = text.AsSpan();

        while (!remaining.IsEmpty)
        {
            if (Rune.DecodeFromUtf16(remaining, out _, out var consumed) != OperationStatus.Done)
                return false;

            remaining = remaining[consumed..];
        }

        return true;
    }
}
