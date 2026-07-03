# Автотест ЛР2: подсчёт элементов массива, значение которых больше
# среднего арифметического массива.
#
# Ожидается, что студент реализует метод `count_above_average(array)`
# в файле lab2/solution.rb — адаптируйте require под фактическую структуру,
# унаследованную от предыдущих потоков курса.

require_relative "../solution"

RSpec.describe "#count_above_average" do
  it "возвращает 0 для пустого массива" do
    expect(count_above_average([])).to eq(0)
  end

  it "считает элементы больше среднего в обычном случае" do
    # среднее = 3, больше среднего: 4, 5 -> 2 элемента
    expect(count_above_average([1, 2, 3, 4, 5])).to eq(2)
  end

  it "возвращает 0, если все элементы равны" do
    expect(count_above_average([7, 7, 7])).to eq(0)
  end

  it "корректно работает с отрицательными числами" do
    # среднее = -2, больше среднего: -1, 0 -> 2 элемента
    expect(count_above_average([-5, -5, -1, 0])).to eq(2)
  end
end
