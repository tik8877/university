class StudentShort
  attr_reader :id, :last_name_initials, :contact, :git

    def initialize(id:, last_name_initials:, contact: nil, git: nil)
    raise ArgumentError, 'ID обязателен' if id.nil? || id.to_s.strip.empty?
    raise ArgumentError, 'Фамилия и инициалы обязательны' if last_name_initials.nil? || last_name_initials.to_s.strip.empty?

    @id = id
    @last_name_initials = last_name_initials
    @contact = contact
    @git = git
  end

  def self.from_student(student)
    raise ArgumentError, 'Ожидается объект класса Student' unless student.is_a?(Student)

    last_name_initials = "#{student.last_name} #{student.first_name[0]}."
    last_name_initials += " #{student.patronymic[0]}." if student.patronymic && !student.patronymic.empty?

    contact = if student.telegram && !student.telegram.empty?
                "telegram - #{student.telegram}"
              elsif student.phone && !student.phone.empty?
                "phone - #{student.phone}"
              elsif student.email && !student.email.empty?
                "email - #{student.email}"
              else
                nil
              end

    new(id: student.id, last_name_initials: last_name_initials, contact: contact, git: student.git)
  end

  def to_s
    parts = ["ID: #{@id}", "ФИО: #{@last_name_initials}"]
    parts << "Контакт: #{@contact}" if @contact
    parts << "Git: #{@git}" if @git
    parts.join(", ")
  end

  def short_info
    parts = [@id.to_s, @last_name_initials]
    parts << @contact if @contact
    parts << "Git: #{@git}" if @git
    parts.join(", ")
  end

  def has_git?
    !@git.nil? && !@git.to_s.strip.empty?
  end

  def has_contact?
    !@contact.nil? && !@contact.to_s.strip.empty?
  end
end