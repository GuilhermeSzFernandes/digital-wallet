variable "alert_emails" {
  description = "Email address to send alerts to"
  type        = list(string)
  sensitive   = true
}