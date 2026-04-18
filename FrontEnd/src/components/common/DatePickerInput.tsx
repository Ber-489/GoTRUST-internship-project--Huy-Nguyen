import { useEffect, useMemo, useState } from 'react';
import { Calendar, ChevronLeft, ChevronRight } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Popover, PopoverContent, PopoverTrigger } from '@/components/ui/popover';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import { cn } from '@/lib/utils';

type DatePickerInputProps = {
  value: string;
  onChange: (value: string) => void;
  placeholder?: string;
  className?: string;
};

const WEEKDAYS = ['T2', 'T3', 'T4', 'T5', 'T6', 'T7', 'CN'];
const MONTH_OPTIONS = Array.from({ length: 12 }, (_, index) => ({
  value: String(index),
  label: `Tháng ${index + 1}`,
}));

function parseIsoDate(value: string) {
  if (!value) return null;
  const [year, month, day] = value.split('-').map(Number);
  if (!year || !month || !day) return null;
  return new Date(year, month - 1, day);
}

function formatIsoDate(date: Date) {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

function formatDisplayDate(value: string) {
  const date = parseIsoDate(value);
  if (!date) return '';
  const day = String(date.getDate()).padStart(2, '0');
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const year = date.getFullYear();
  return `${day}/${month}/${year}`;
}

function getMonthMatrix(month: Date) {
  const year = month.getFullYear();
  const monthIndex = month.getMonth();
  const firstDay = new Date(year, monthIndex, 1);
  const lastDay = new Date(year, monthIndex + 1, 0);

  const startOffset = (firstDay.getDay() + 6) % 7;
  const totalCells = Math.ceil((startOffset + lastDay.getDate()) / 7) * 7;

  return Array.from({ length: totalCells }, (_, index) => {
    const dayNumber = index - startOffset + 1;
    return new Date(year, monthIndex, dayNumber);
  });
}

export function DatePickerInput({
  value,
  onChange,
  placeholder = 'Chọn ngày',
  className,
}: DatePickerInputProps) {
  const [open, setOpen] = useState(false);
  const [visibleMonth, setVisibleMonth] = useState(() => parseIsoDate(value) ?? new Date());

  useEffect(() => {
    const parsed = parseIsoDate(value);
    if (parsed) {
      setVisibleMonth(parsed);
    }
  }, [value]);

  const selectedDate = parseIsoDate(value);
  const displayValue = formatDisplayDate(value);
  const days = useMemo(() => getMonthMatrix(visibleMonth), [visibleMonth]);
  const monthLabel = visibleMonth.toLocaleDateString('vi-VN', { month: 'long', year: 'numeric' });
  const today = new Date();
  const currentYear = today.getFullYear();
  const selectedYear = selectedDate?.getFullYear() ?? visibleMonth.getFullYear();
  const yearOptions = useMemo(() => {
    const startYear = Math.min(currentYear - 80, selectedYear - 20);
    const endYear = Math.max(currentYear + 10, selectedYear + 5);
    return Array.from({ length: endYear - startYear + 1 }, (_, index) => startYear + index);
  }, [currentYear, selectedYear]);

  return (
    <Popover open={open} onOpenChange={setOpen}>
      <PopoverTrigger asChild>
        <Button
          type="button"
          variant="outline"
          className={cn(
            'h-10 w-full justify-start bg-white pl-3 pr-3 text-left font-normal',
            !displayValue && 'text-gray-400',
            className,
          )}
        >
          <Calendar className="mr-2 h-4 w-4 text-gray-400" />
          <span>{displayValue || placeholder}</span>
        </Button>
      </PopoverTrigger>
      <PopoverContent align="start" className="w-[296px] bg-white p-3">
        <div className="mb-3 flex items-center justify-between">
          <Button
            type="button"
            variant="ghost"
            size="icon"
            className="h-8 w-8"
            onClick={() => setVisibleMonth(new Date(visibleMonth.getFullYear(), visibleMonth.getMonth() - 1, 1))}
          >
            <ChevronLeft className="h-4 w-4" />
          </Button>
          <div className="text-sm font-semibold capitalize">{monthLabel}</div>
          <Button
            type="button"
            variant="ghost"
            size="icon"
            className="h-8 w-8"
            onClick={() => setVisibleMonth(new Date(visibleMonth.getFullYear(), visibleMonth.getMonth() + 1, 1))}
          >
            <ChevronRight className="h-4 w-4" />
          </Button>
        </div>

        <div className="mb-3 grid grid-cols-2 gap-2">
          <Select
            value={String(visibleMonth.getMonth())}
            onValueChange={(value) => {
              setVisibleMonth(new Date(visibleMonth.getFullYear(), Number(value), 1));
            }}
          >
            <SelectTrigger className="h-9 w-full bg-white">
              <SelectValue placeholder="Chọn tháng" />
            </SelectTrigger>
            <SelectContent className="bg-white">
              {MONTH_OPTIONS.map((month) => (
                <SelectItem key={month.value} value={month.value}>
                  {month.label}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>

          <Select
            value={String(visibleMonth.getFullYear())}
            onValueChange={(value) => {
              setVisibleMonth(new Date(Number(value), visibleMonth.getMonth(), 1));
            }}
          >
            <SelectTrigger className="h-9 w-full bg-white">
              <SelectValue placeholder="Chọn năm" />
            </SelectTrigger>
            <SelectContent className="max-h-72 bg-white">
              {yearOptions.map((year) => (
                <SelectItem key={year} value={String(year)}>
                  {year}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>

        <div className="grid grid-cols-7 gap-1 text-center text-xs text-muted-foreground">
          {WEEKDAYS.map((weekday) => (
            <div key={weekday} className="py-1 font-medium">
              {weekday}
            </div>
          ))}
        </div>

        <div className="mt-1 grid grid-cols-7 gap-1">
          {days.map((day) => {
            const isCurrentMonth = day.getMonth() === visibleMonth.getMonth();
            const isSelected = selectedDate
              ? day.getFullYear() === selectedDate.getFullYear()
                && day.getMonth() === selectedDate.getMonth()
                && day.getDate() === selectedDate.getDate()
              : false;
            const isToday =
              day.getFullYear() === today.getFullYear() &&
              day.getMonth() === today.getMonth() &&
              day.getDate() === today.getDate();

            return (
              <Button
                key={day.toISOString()}
                type="button"
                variant="ghost"
                className={cn(
                  'h-9 w-9 rounded-md p-0 text-sm font-normal',
                  !isCurrentMonth && 'text-muted-foreground/40',
                  isToday && !isSelected && 'border border-gray-300',
                  isSelected && 'bg-black text-white hover:bg-black/90 hover:text-white',
                )}
                onClick={() => {
                  onChange(formatIsoDate(day));
                  setOpen(false);
                }}
              >
                {day.getDate()}
              </Button>
            );
          })}
        </div>

        <div className="mt-3 flex justify-between gap-2">
          <Button
            type="button"
            variant="outline"
            className="flex-1 bg-white"
            onClick={() => {
              onChange('');
              setOpen(false);
            }}
          >
            Xóa
          </Button>
          <Button
            type="button"
            className="flex-1 bg-black text-white hover:bg-black/90"
            onClick={() => {
              const now = new Date();
              onChange(formatIsoDate(now));
              setVisibleMonth(now);
              setOpen(false);
            }}
          >
            Hôm nay
          </Button>
        </div>
      </PopoverContent>
    </Popover>
  );
}
