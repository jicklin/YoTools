using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YoTools.ViewModels.Tools;

public partial class TimestampToolViewModel : ViewModelBase
{
    // ===== 时间戳转日期 =====
    [ObservableProperty]
    private string _timestampInput = string.Empty;
    
    [ObservableProperty]
    private bool _isMilliseconds = false;
    
    [ObservableProperty]
    private string _convertedDateTime = string.Empty;
    
    // ===== 日期转时间戳 =====
    [ObservableProperty]
    private DateTime? _selectedDate = DateTime.Today;
    
    [ObservableProperty]
    private int _selectedHour = DateTime.Now.Hour;
    
    [ObservableProperty]
    private int _selectedMinute = DateTime.Now.Minute;
    
    [ObservableProperty]
    private int _selectedSecond = DateTime.Now.Second;
    
    [ObservableProperty]
    private string _convertedTimestampSeconds = string.Empty;
    
    [ObservableProperty]
    private string _convertedTimestampMillis = string.Empty;
    
    // ===== 时间偏移计算 =====
    [ObservableProperty]
    private DateTime? _baseDate = DateTime.Today;
    
    [ObservableProperty]
    private int _baseHour = DateTime.Now.Hour;
    
    [ObservableProperty]
    private int _baseMinute = DateTime.Now.Minute;
    
    [ObservableProperty]
    private int _baseSecond = DateTime.Now.Second;
    
    [ObservableProperty]
    private int _offsetDays;
    
    [ObservableProperty]
    private int _offsetHours;
    
    [ObservableProperty]
    private int _offsetMinutes;
    
    [ObservableProperty]
    private int _offsetSeconds;
    
    [ObservableProperty]
    private string _calculatedDateTime = string.Empty;
    
    [ObservableProperty]
    private string _calculatedTimestamp = string.Empty;
    
    // ===== 当前时间 =====
    [ObservableProperty]
    private string _currentDateTime = string.Empty;
    
    [ObservableProperty]
    private string _currentTimestampSeconds = string.Empty;
    
    [ObservableProperty]
    private string _currentTimestampMillis = string.Empty;
    
    // ===== 时间差计算 =====
    [ObservableProperty]
    private DateTime? _diffStartDate = DateTime.Today;
    
    [ObservableProperty]
    private int _diffStartHour = 0;
    
    [ObservableProperty]
    private int _diffStartMinute = 0;
    
    [ObservableProperty]
    private int _diffStartSecond = 0;
    
    [ObservableProperty]
    private DateTime? _diffEndDate = DateTime.Today;
    
    [ObservableProperty]
    private int _diffEndHour = 23;
    
    [ObservableProperty]
    private int _diffEndMinute = 59;
    
    [ObservableProperty]
    private int _diffEndSecond = 59;
    
    [ObservableProperty]
    private string _timeDifferenceResult = string.Empty;
    
    // ===== 时区转换 =====
    [ObservableProperty]
    private DateTime? _tzSourceDate = DateTime.Today;
    
    [ObservableProperty]
    private int _tzSourceHour = DateTime.Now.Hour;
    
    [ObservableProperty]
    private int _tzSourceMinute = DateTime.Now.Minute;
    
    [ObservableProperty]
    private int _tzSourceSecond = DateTime.Now.Second;
    
    [ObservableProperty]
    private string _selectedSourceTimeZone = "Asia/Shanghai";
    
    [ObservableProperty]
    private string _selectedTargetTimeZone = "America/New_York";
    
    [ObservableProperty]
    private string _tzConvertedResult = string.Empty;
    
    // ===== 周数计算 =====
    [ObservableProperty]
    private DateTime? _weekDate = DateTime.Today;
    
    [ObservableProperty]
    private string _weekNumberResult = string.Empty;
    
    // ===== Cron 表达式解析 =====
    [ObservableProperty]
    private string _cronExpression = "0 0 * * *";
    
    [ObservableProperty]
    private string _cronDescription = "";
    
    [ObservableProperty]
    private string _cronNextExecutions = "";

    // ===== 解析后的字段值（用于显示分解） =====
    [ObservableProperty]
    private string _parsedSecond = "*";
    
    [ObservableProperty]
    private string _parsedMinute = "*";
    
    [ObservableProperty]
    private string _parsedHour = "*";
    
    [ObservableProperty]
    private string _parsedDay = "*";
    
    [ObservableProperty]
    private string _parsedMonth = "*";
    
    [ObservableProperty]
    private string _parsedWeek = "*";
    
    [ObservableProperty]
    private string _parsedYear = "*";

    // ===== Cron 生成器 =====
    public CronFieldViewModel CronSecond { get; }
    public CronFieldViewModel CronMinute { get; }
    public CronFieldViewModel CronHour { get; }
    public CronFieldViewModel CronDay { get; }
    public CronFieldViewModel CronMonth { get; }
    public CronFieldViewModel CronWeek { get; }
    public CronFieldViewModel CronYear { get; }
    
    [ObservableProperty]
    private string _statusMessage = string.Empty;
    
    // 常用时区列表
    public List<string> TimeZones { get; } = new()
    {
        "Asia/Shanghai",      // 中国 UTC+8
        "Asia/Tokyo",         // 日本 UTC+9
        "Asia/Seoul",         // 韩国 UTC+9
        "Asia/Singapore",     // 新加坡 UTC+8
        "Asia/Hong_Kong",     // 香港 UTC+8
        "Europe/London",      // 英国 UTC+0/+1
        "Europe/Paris",       // 法国 UTC+1/+2
        "Europe/Berlin",      // 德国 UTC+1/+2
        "America/New_York",   // 美东 UTC-5/-4
        "America/Los_Angeles",// 美西 UTC-8/-7
        "America/Chicago",    // 美中 UTC-6/-5
        "Australia/Sydney",   // 悉尼 UTC+10/+11
        "Pacific/Auckland",   // 新西兰 UTC+12/+13
        "UTC"                 // 协调世界时
    };
    
    public TimestampToolViewModel()
    {
        // 初始化 Cron 生成器字段
        CronSecond = new CronFieldViewModel("秒", 0, 59, UpdateCronExpressionFromGenerator, i => i.ToString("D2"));
        CronMinute = new CronFieldViewModel("分钟", 0, 59, UpdateCronExpressionFromGenerator, i => i.ToString("D2"));
        CronHour = new CronFieldViewModel("小时", 0, 23, UpdateCronExpressionFromGenerator, i => i.ToString("D2"));
        CronDay = new CronFieldViewModel("日期", 1, 31, UpdateCronExpressionFromGenerator, i => i.ToString("D2"));
        CronMonth = new CronFieldViewModel("月份", 1, 12, UpdateCronExpressionFromGenerator, i => i.ToString("D2"));
        
        CronWeek = new CronFieldViewModel("周几", 0, 6, UpdateCronExpressionFromGenerator, i => i switch
        {
            0 => "星期日",
            1 => "星期一",
            2 => "星期二",
            3 => "星期三",
            4 => "星期四",
            5 => "星期五",
            6 => "星期六",
            _ => i.ToString()
        });
        
        // 年份：默认从当前年到当前年+10，或者更宽泛。通常 Cron 年是可选的，这里给个大范围 2024-2099
        var currentYear = DateTime.Now.Year;
        CronYear = new CronFieldViewModel("年", currentYear, 2099, UpdateCronExpressionFromGenerator);
        // 年份默认使用 "Every" (*)，如果不填通常解析为 *
        
        RefreshCurrentTime();
        CalculateWeekNumber();
    }

    private void UpdateCronExpressionFromGenerator()
    {
        try
        {
            var second = CronSecond.Generate();
            var minute = CronMinute.Generate();
            var hour = CronHour.Generate();
            var day = CronDay.Generate();
            var month = CronMonth.Generate();
            var week = CronWeek.Generate();
            var year = CronYear.Generate();

            // 如果日期和周几都被指定了（不是 * 也不是 ?），那么 Cron 通常要求其中一个是 ?
            // 为了兼顾大多数 Cron 解析器 (如 Quartz)，如果 DayOfWeek 指定了，DayOfMonth 通常是 ?
            if (week != "*" && day == "*") day = "?";
            else if (day != "*" && week == "*") week = "?";
            
            // 如果两个都是 *，Quartz 通常要求一个是 ?。默认让 DayOfMonth = ?
            if (day == "*" && week == "*") day = "?";

            // 组合表达式: Seconds Minutes Hours DayofMonth Month DayofWeek [Year]
            // 如果 Year 是 *，可以省略吗？Quartz 是支持 optional year 的。
            // 但如果用户特意选了 Every Year (*)，我们输出它也无妨，或者检查是否必须输出。
            // 简单起见，如果 Year 是 *，我们省略它以生成 6 段表达式（更通用），除非用户选了具体的。
            // 不过 cron.ren 截图里有年。我们先输出完整 7 段，或者根据 Year 是否 Every 来决定。
            // 既然我们要"仿照"，通常为了兼容性，如果 Year == "*"，很多生成器会省略。
            // 但 6 段表达式通常是 S M H D M W，没有 Year。
            // 让我们始终输出 6 段，除非 Year 不是 "*"。
            
            if (CronYear.IsTypeEvery)
            {
                 CronExpression = $"{second} {minute} {hour} {day} {month} {week}";
            }
            else
            {
                 CronExpression = $"{second} {minute} {hour} {day} {month} {week} {year}";
            }
            
            // 自动解析
            ParseCron(); 
        }
        catch (Exception ex)
        {
            StatusMessage = $"生成失败: {ex.Message}";
        }
    }
    
    [RelayCommand]
    private void RefreshCurrentTime()
    {
        var now = DateTimeOffset.Now;
        CurrentDateTime = now.ToString("yyyy-MM-dd HH:mm:ss");
        CurrentTimestampSeconds = now.ToUnixTimeSeconds().ToString();
        CurrentTimestampMillis = now.ToUnixTimeMilliseconds().ToString();
    }
    
    [RelayCommand]
    private void TimestampToDate()
    {
        if (string.IsNullOrWhiteSpace(TimestampInput))
        {
            StatusMessage = "请输入时间戳";
            return;
        }
        
        if (!long.TryParse(TimestampInput.Trim(), out var timestamp))
        {
            StatusMessage = "✗ 无效的时间戳格式";
            return;
        }
        
        try
        {
            DateTimeOffset dateTime;
            if (IsMilliseconds || timestamp > 9999999999)
            {
                // 自动检测：如果数值超过10位，认为是毫秒
                dateTime = DateTimeOffset.FromUnixTimeMilliseconds(timestamp);
            }
            else
            {
                dateTime = DateTimeOffset.FromUnixTimeSeconds(timestamp);
            }
            
            ConvertedDateTime = dateTime.LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            StatusMessage = "✓ 转换成功";
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 转换失败: {ex.Message}";
        }
    }
    
    [RelayCommand]
    private void DateToTimestamp()
    {
        try
        {
            if (SelectedDate == null)
            {
                StatusMessage = "请选择日期";
                return;
            }
            
            var date = SelectedDate.Value;
            var dateTime = new DateTimeOffset(
                date.Year,
                date.Month,
                date.Day,
                SelectedHour,
                SelectedMinute,
                SelectedSecond,
                TimeSpan.FromHours(8) // 东八区
            );
            
            ConvertedTimestampSeconds = dateTime.ToUnixTimeSeconds().ToString();
            ConvertedTimestampMillis = dateTime.ToUnixTimeMilliseconds().ToString();
            StatusMessage = "✓ 转换成功";
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 转换失败: {ex.Message}";
        }
    }
    
    [RelayCommand]
    private void CalculateOffset()
    {
        try
        {
            if (BaseDate == null)
            {
                StatusMessage = "请选择基准日期";
                return;
            }
            
            var date = BaseDate.Value;
            var baseDateTime = new DateTimeOffset(
                date.Year,
                date.Month,
                date.Day,
                BaseHour,
                BaseMinute,
                BaseSecond,
                TimeSpan.FromHours(8)
            );
            
            var result = baseDateTime
                .AddDays(OffsetDays)
                .AddHours(OffsetHours)
                .AddMinutes(OffsetMinutes)
                .AddSeconds(OffsetSeconds);
            
            CalculatedDateTime = result.LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss");
            CalculatedTimestamp = result.ToUnixTimeSeconds().ToString();
            StatusMessage = "✓ 计算成功";
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 计算失败: {ex.Message}";
        }
    }
    
    [RelayCommand]
    private void CalculateTimeDifference()
    {
        try
        {
            if (DiffStartDate == null || DiffEndDate == null)
            {
                StatusMessage = "请选择开始和结束日期";
                return;
            }
            
            var sDate = DiffStartDate.Value;
            var start = new DateTimeOffset(
                sDate.Year,
                sDate.Month,
                sDate.Day,
                DiffStartHour,
                DiffStartMinute,
                DiffStartSecond,
                TimeSpan.FromHours(8)
            );
            
            var eDate = DiffEndDate.Value;
            var end = new DateTimeOffset(
                eDate.Year,
                eDate.Month,
                eDate.Day,
                DiffEndHour,
                DiffEndMinute,
                DiffEndSecond,
                TimeSpan.FromHours(8)
            );
            
            var diff = end - start;
            var totalSeconds = (long)diff.TotalSeconds;
            var days = (int)diff.TotalDays;
            var hours = diff.Hours;
            var minutes = diff.Minutes;
            var seconds = diff.Seconds;
            
            TimeDifferenceResult = $"相差 {days} 天 {hours} 小时 {minutes} 分钟 {seconds} 秒\n" +
                                   $"共 {(long)diff.TotalHours} 小时 / {(long)diff.TotalMinutes} 分钟 / {totalSeconds} 秒";
            StatusMessage = "✓ 计算成功";
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 计算失败: {ex.Message}";
        }
    }
    
    [RelayCommand]
    private void SetNow()
    {
        var now = DateTime.Now;
        SelectedDate = now.Date;
        SelectedHour = now.Hour;
        SelectedMinute = now.Minute;
        SelectedSecond = now.Second;
        DateToTimestamp();
    }
    
    [RelayCommand]
    private void SetBaseNow()
    {
        var now = DateTime.Now;
        BaseDate = now.Date;
        BaseHour = now.Hour;
        BaseMinute = now.Minute;
        BaseSecond = now.Second;
    }
    
    [RelayCommand]
    private void ConvertTimeZone()
    {
        try
        {
            if (TzSourceDate == null)
            {
                StatusMessage = "请选择源日期";
                return;
            }
            
            var sourceTimeZone = TimeZoneInfo.FindSystemTimeZoneById(GetSystemTimeZoneId(SelectedSourceTimeZone));
            var targetTimeZone = TimeZoneInfo.FindSystemTimeZoneById(GetSystemTimeZoneId(SelectedTargetTimeZone));
            
            var date = TzSourceDate.Value;
            var sourceDateTime = new DateTime(
                date.Year,
                date.Month,
                date.Day,
                TzSourceHour,
                TzSourceMinute,
                TzSourceSecond
            );
            
            var utcTime = TimeZoneInfo.ConvertTimeToUtc(sourceDateTime, sourceTimeZone);
            var targetTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, targetTimeZone);
            
            TzConvertedResult = $"{targetTime:yyyy-MM-dd HH:mm:ss} ({SelectedTargetTimeZone})";
            StatusMessage = "✓ 时区转换成功";
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 时区转换失败: {ex.Message}";
        }
    }
    
    [RelayCommand]
    private void SetTzNow()
    {
        var now = DateTime.Now;
        TzSourceDate = now.Date;
        TzSourceHour = now.Hour;
        TzSourceMinute = now.Minute;
        TzSourceSecond = now.Second;
    }
    
    [RelayCommand]
    private void CalculateWeekNumber()
    {
        try
        {
            if (WeekDate == null)
            {
                StatusMessage = "请选择日期";
                return;
            }
            
            var date = WeekDate.Value;
            var cal = CultureInfo.CurrentCulture.Calendar;
            var weekOfYear = cal.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            var dayOfYear = date.DayOfYear;
            var dayOfWeek = date.DayOfWeek;
            var quarter = (date.Month - 1) / 3 + 1;
            
            var dayOfWeekCn = dayOfWeek switch
            {
                DayOfWeek.Monday => "星期一",
                DayOfWeek.Tuesday => "星期二",
                DayOfWeek.Wednesday => "星期三",
                DayOfWeek.Thursday => "星期四",
                DayOfWeek.Friday => "星期五",
                DayOfWeek.Saturday => "星期六",
                DayOfWeek.Sunday => "星期日",
                _ => ""
            };
            
            WeekNumberResult = $"第 {weekOfYear} 周 | {dayOfWeekCn} | 第 {quarter} 季度 | 年第 {dayOfYear} 天";
            StatusMessage = "✓ 计算成功";
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 计算失败: {ex.Message}";
        }
    }
    
    [RelayCommand]
    private void ParseCron()
    {
        if (string.IsNullOrWhiteSpace(CronExpression))
        {
            StatusMessage = "请输入 Cron 表达式";
            return;
        }
        
        try
        {
            var parts = CronExpression.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            if (parts.Length < 5 || parts.Length > 7)
            {
                StatusMessage = "✗ Cron 表达式格式错误，应为 5-7 个字段";
                CronDescription = "";
                CronNextExecutions = "";
                return;
            }
            
            // 解析各字段 - 根据字段数量确定格式
            string second, minute, hour, dayOfMonth, month, dayOfWeek, year;
            
            if (parts.Length == 5)
            {
                // 传统 5 字段: Min Hour Day Month Week
                second = "0";
                minute = parts[0];
                hour = parts[1];
                dayOfMonth = parts[2];
                month = parts[3];
                dayOfWeek = parts[4];
                year = "*";
            }
            else if (parts.Length == 6)
            {
                // 6 字段: Sec Min Hour Day Month Week
                second = parts[0];
                minute = parts[1];
                hour = parts[2];
                dayOfMonth = parts[3];
                month = parts[4];
                dayOfWeek = parts[5];
                year = "*";
            }
            else // 7 fields
            {
                // 7 字段: Sec Min Hour Day Month Week Year
                second = parts[0];
                minute = parts[1];
                hour = parts[2];
                dayOfMonth = parts[3];
                month = parts[4];
                dayOfWeek = parts[5];
                year = parts[6];
            }
            
            // 更新解析后的字段值用于显示
            ParsedSecond = second;
            ParsedMinute = minute;
            ParsedHour = hour;
            ParsedDay = dayOfMonth;
            ParsedMonth = month;
            ParsedWeek = dayOfWeek;
            ParsedYear = year;
            
            // 生成描述
            var desc = new System.Text.StringBuilder();
            desc.Append("执行时间: ");
            
            // 秒
            if (second != "0" && second != "*")
            {
                if (second.StartsWith("*/")) desc.Append($"每 {second[2..]} 秒, ");
                else desc.Append($"第 {second} 秒, ");
            }
            
            // 分钟
            if (minute == "*") desc.Append("每分钟");
            else if (minute.StartsWith("*/")) desc.Append($"每 {minute[2..]} 分钟");
            else desc.Append($"第 {minute} 分钟");
            
            desc.Append(", ");
            
            // 小时
            if (hour == "*") desc.Append("每小时");
            else if (hour.StartsWith("*/")) desc.Append($"每 {hour[2..]} 小时");
            else desc.Append($"{hour} 点");
            
            desc.Append(", ");
            
            // 日
            if (dayOfMonth == "*") desc.Append("每天");
            else if (dayOfMonth == "?") desc.Append("任意日");
            else desc.Append($"第 {dayOfMonth} 日");
            
            desc.Append(", ");
            
            // 月
            if (month == "*") desc.Append("每月");
            else desc.Append($"{month} 月");
            
            desc.Append(", ");
            
            // 周几
            if (dayOfWeek == "*" || dayOfWeek == "?") desc.Append("任意星期");
            else
            {
                var weekDays = new[] { "日", "一", "二", "三", "四", "五", "六" };
                if (int.TryParse(dayOfWeek, out var dow) && dow >= 0 && dow <= 6)
                    desc.Append($"星期{weekDays[dow]}");
                else
                    desc.Append($"星期({dayOfWeek})");
            }
            
            // 年
            if (year != "*")
            {
                desc.Append($", {year} 年");
            }
            
            CronDescription = desc.ToString();
            
            // 计算下次执行时间
            var nextTimes = new System.Text.StringBuilder();
            var now = DateTime.Now;
            var count = 0;
            
            // 从当前时间的下一秒开始查找
            var current = now.AddSeconds(1);
            
            // 最多搜索范围：如果有秒级精度，搜索1小时；否则搜索30天
            var hasSecondPrecision = second != "*" && second != "0";
            var maxIterations = hasSecondPrecision ? 3600 : (30 * 24 * 60); // 秒或分钟
            var incrementUnit = hasSecondPrecision ? TimeSpan.FromSeconds(1) : TimeSpan.FromMinutes(1);
            
            for (int i = 0; i < maxIterations && count < 10; i++)
            {
                if (MatchesCron(current, second, minute, hour, dayOfMonth, month, dayOfWeek, year))
                {
                    nextTimes.AppendLine(current.ToString("yyyy-MM-dd HH:mm:ss"));
                    count++;
                }
                current = current.Add(incrementUnit);
            }
            
            CronNextExecutions = count > 0 ? nextTimes.ToString().TrimEnd() : "无法计算下次执行时间";
            StatusMessage = "✓ Cron 表达式解析成功";
        }
        catch (Exception ex)
        {
            StatusMessage = $"✗ 解析失败: {ex.Message}";
        }
    }
    
    private bool MatchesCron(DateTime dt, string second, string minute, string hour, string dayOfMonth, string month, string dayOfWeek, string year)
    {
        // 基础字段匹配
        if (!MatchesField(dt.Second, second, 0, 59)) return false;
        if (!MatchesField(dt.Minute, minute, 0, 59)) return false;
        if (!MatchesField(dt.Hour, hour, 0, 23)) return false;
        if (!MatchesField(dt.Month, month, 1, 12)) return false;
        if (!MatchesField(dt.Year, year, 1970, 2099)) return false;
        
        // Day/Week 特殊处理：Quartz 规范
        // 如果 Day 和 Week 都不是 ?，则需要满足其中一个（OR 关系）
        // 如果其中一个是 ?，则只检查另一个
        var daySpecified = dayOfMonth != "?" && dayOfMonth != "*";
        var weekSpecified = dayOfWeek != "?" && dayOfWeek != "*";
        
        if (daySpecified && weekSpecified)
        {
            // 两者都指定时，满足任一即可
            return MatchesField(dt.Day, dayOfMonth, 1, 31) || MatchesDayOfWeek(dt.DayOfWeek, dayOfWeek);
        }
        else if (daySpecified)
        {
            // 只检查日期
            return MatchesField(dt.Day, dayOfMonth, 1, 31);
        }
        else if (weekSpecified)
        {
            // 只检查星期
            return MatchesDayOfWeek(dt.DayOfWeek, dayOfWeek);
        }
        else
        {
            // 两者都是通配符，每天都匹配
            return true;
        }
    }
    
    private bool MatchesField(int value, string field, int min, int max)
    {
        if (field == "*" || field == "?") return true;
        
        // 处理间隔：*/N 或 start/step
        if (field.Contains('/'))
        {
            var parts = field.Split('/');
            if (parts.Length == 2 && int.TryParse(parts[1], out var step))
            {
                if (parts[0] == "*")
                {
                    // */N 形式：从 min 开始，每 N 个值
                    return (value - min) % step == 0;
                }
                else if (int.TryParse(parts[0], out var start))
                {
                    // start/N 形式：从 start 开始，每 N 个值
                    return value >= start && (value - start) % step == 0;
                }
            }
        }
        
        // 处理列表：1,3,5
        if (field.Contains(','))
        {
            var values = field.Split(',');
            foreach (var v in values)
            {
                if (int.TryParse(v.Trim(), out var parsed) && parsed == value)
                    return true;
            }
            return false;
        }
        
        // 处理范围：10-20
        if (field.Contains('-'))
        {
            var range = field.Split('-');
            if (range.Length == 2 && 
                int.TryParse(range[0], out var start) && 
                int.TryParse(range[1], out var end))
            {
                return value >= start && value <= end;
            }
        }
        
        // 处理单个值
        if (int.TryParse(field, out var exact))
            return exact == value;
        
        return false;
    }
    
    private bool MatchesDayOfWeek(DayOfWeek dow, string field)
    {
        if (field == "*" || field == "?") return true;
        
        // Cron 标准: 0 = Sunday, 1-6 = Monday-Saturday
        // 也支持 7 = Sunday (alternative)
        // C# DayOfWeek: Sunday=0, Monday=1, ..., Saturday=6
        var dowInt = (int)dow; // 0=Sun, 1=Mon, ..., 6=Sat
        
        // 直接匹配 0-6
        return MatchesField(dowInt, field, 0, 6);
    }
    
    private string GetSystemTimeZoneId(string ianaId)
    {
        // 简单的IANA到Windows时区ID映射
        return ianaId switch
        {
            "Asia/Shanghai" => OperatingSystem.IsWindows() ? "China Standard Time" : "Asia/Shanghai",
            "Asia/Tokyo" => OperatingSystem.IsWindows() ? "Tokyo Standard Time" : "Asia/Tokyo",
            "Asia/Seoul" => OperatingSystem.IsWindows() ? "Korea Standard Time" : "Asia/Seoul",
            "Asia/Singapore" => OperatingSystem.IsWindows() ? "Singapore Standard Time" : "Asia/Singapore",
            "Asia/Hong_Kong" => OperatingSystem.IsWindows() ? "China Standard Time" : "Asia/Hong_Kong",
            "Europe/London" => OperatingSystem.IsWindows() ? "GMT Standard Time" : "Europe/London",
            "Europe/Paris" => OperatingSystem.IsWindows() ? "Romance Standard Time" : "Europe/Paris",
            "Europe/Berlin" => OperatingSystem.IsWindows() ? "W. Europe Standard Time" : "Europe/Berlin",
            "America/New_York" => OperatingSystem.IsWindows() ? "Eastern Standard Time" : "America/New_York",
            "America/Los_Angeles" => OperatingSystem.IsWindows() ? "Pacific Standard Time" : "America/Los_Angeles",
            "America/Chicago" => OperatingSystem.IsWindows() ? "Central Standard Time" : "America/Chicago",
            "Australia/Sydney" => OperatingSystem.IsWindows() ? "AUS Eastern Standard Time" : "Australia/Sydney",
            "Pacific/Auckland" => OperatingSystem.IsWindows() ? "New Zealand Standard Time" : "Pacific/Auckland",
            "UTC" => "UTC",
            _ => ianaId
        };
    }
}

