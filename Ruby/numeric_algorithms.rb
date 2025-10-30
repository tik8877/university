#2.1
def gcd(a, b)
  while b != 0
    a, b = b, a % b
  end
  a
end
def eulers(n)
  return 0 if n <= 0
  count = 0
  (1..n).each do |i|
    count += 1 if gcd(n, i) == 1
  end
  count
end

#2/2
def sum_of_digits_divisible_by_three(n)
  n = n.to_i.abs
  sum = 0
  while n > 0
    digit = n % 10
    sum += digit if digit % 3 == 0
    n = n / 10
  end
  sum
end

#3.3
def find_divisors(n)
  divisors = []
  (1..Math.sqrt(n).to_i).each do |i|
    if n % i == 0
      divisors << i
      divisors << n / i unless i == n / i
    end
  end
  divisors.sort
end

def coprime_divisor(n)
  digits = n.to_s.chars.uniq.map(&:to_i) - [0]
  divisors = find_divisors(n) - [1]
  best_divisor = nil
  max_coprime_digits = -1
  divisors.each do |d|
    count_coprime = digits.count { |digit| gcd(d, digit) == 1 }
    if count_coprime > max_coprime_digits ||
       (count_coprime == max_coprime_digits && (best_divisor.nil? || d < best_divisor))
      max_coprime_digits = count_coprime
      best_divisor = d
    end
  end
  best_divisor
end


if ARGV.length < 2
  puts "Использование: ruby main.rb <method> <console|file> [filename]"
  exit
end

method = ARGV[0].to_i
input_type = ARGV[1]
numbers = []

if input_type == "console"
  print "Введите число n: "
  numbers << STDIN.gets.to_i
elsif input_type == "file"
  if ARGV.length < 3
    puts "Ошибка: не указан файл"
    exit
  end
  filename = ARGV[2]
  unless File.exist?(filename)
    puts "Ошибка: файл не найден"
    exit
  end
  numbers = File.read(filename).split.map(&:to_i)
else
  puts "Ошибка: второй аргумент должен быть 'console' или 'file'"
  exit
end

numbers.each do |n|
  result =
    case method
    when 1 then eulers(n)
    when 2 then sum_of_digits_divisible_by_three(n)
    when 3 then coprime_divisor(n)
    else
      "Ошибка: неизвестный метод #{method}"
    end
  puts "Результат для #{n}: #{result}"
end
