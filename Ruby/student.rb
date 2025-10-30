class Student
  attr_reader :id
  attr_accessor :last_name, :first_name, :patronymic, :git

  def initialize(last_name:, first_name:, patronymic: nil, id: nil, phone: nil, telegram: nil, email: nil, git: nil)
    self.last_name = last_name
    self.first_name = first_name
    self.patronymic = patronymic if patronymic
    @id = id
    self.phone = phone if phone
    self.telegram = telegram if telegram
    self.email = email if email
    self.git = git if git
  end

  def contact
    return "telegram - #{@telegram}" if @telegram && self.class.valid_telegram?(@telegram)
    return "email - #{@email}" if @email && self.class.valid_email?(@email)
    return "phone - #{@phone}" if @phone && self.class.valid_phone?(@phone)
    nil
  end

  def contact=(contacts)
    self.phone = contacts[:phone] if contacts.key?(:phone)
    self.telegram = contacts[:telegram] if contacts.key?(:telegram)
    self.email = contacts[:email] if contacts.key?(:email)
  end

  def last_name_initials
    initials = "#{@first_name[0]}." if @first_name
    initials += " #{@patronymic[0]}." if @patronymic && !@patronymic.empty?
    "#{@last_name} #{initials}".strip
  end

  def to_s
    info = []
    info << "ID: #{@id}" if @id
    info << "Фамилия: #{@last_name}"
    info << "Имя: #{@first_name}"
    info << "Отчество: #{@patronymic}" if @patronymic && !@patronymic.empty?
    info << "Телефон: #{@phone}" if @phone
    info << "Телеграм: #{@telegram}" if @telegram
    info << "Почта: #{@email}" if @email
    info << "Гит: #{@git}" if @git
    info.join(", ")
  end

  def short_info
    info = []
    info << "ID: #{@id}" if @id
    info << last_name_initials
    info << contact if contact
    info << "git: #{@git}" if has_git?
    info.join(", ")
  end

  def has_git?
    !@git.nil? && !@git.empty?
  end

  def has_contact?
    (!@phone.nil? && self.class.valid_phone?(@phone)) || 
    (!@telegram.nil? && self.class.valid_telegram?(@telegram)) || 
    (!@email.nil? && self.class.valid_email?(@email))
  end

  def last_name=(value)
    raise ArgumentError, "Невалидная фамилия" unless self.class.valid_name?(value)
    @last_name = value
  end

  def first_name=(value)
    raise ArgumentError, "Невалидное имя" unless self.class.valid_name?(value)
    @first_name = value
  end

  def patronymic=(value)
    raise ArgumentError, "Невалидное отчество" if value && !self.class.valid_name?(value)
    @patronymic = value
  end

  def phone=(value)
    raise ArgumentError, "Невалидный телефон" if value && !self.class.valid_phone?(value)
    @phone = value
  end

  def telegram=(value)
    raise ArgumentError, "Невалидный telegram" if value && !self.class.valid_telegram?(value)
    @telegram = value
  end

  def email=(value)
    raise ArgumentError, "Невалидный email" if value && !self.class.valid_email?(value)
    @email = value
  end

  def git=(value)
    raise ArgumentError, "Невалидный git" if value && !self.class.valid_git?(value)
    @git = value
  end

  class << self
    def valid_name?(val)
      !val.nil? && val.match?(/\A[А-ЯA-ZЁ][а-яa-zё]+\z/)
    end

    def valid_email?(val)
      return true if val.nil? || val.empty?
      val.match?(/\A[\w+\-.]+@[a-z\d\-.]+\.[a-z]+\z/i)
    end

    def valid_phone?(val)
      return true if val.nil? || val.empty?
      val.match?(/^(\+7|8)?[\s\-\(]?(\d{3})[\s\-\)]?(\d{3})[\s\-]?(\d{2})[\s\-]?(\d{2})$/)
    end

    def valid_telegram?(val)
      return true if val.nil? || val.empty?
      val.match?(/^@[A-Za-z0-9_]{5,32}$/)
    end

    def valid_git?(val)
      return true if val.nil? || val.empty?
      val.is_a?(String) && val.match?(/^https:\/\/(github|gitlab)\.com\/[a-zA-Z0-9_-]+\/?$/)
    end
  end

  private
    
  attr_reader :phone, :telegram, :email
end