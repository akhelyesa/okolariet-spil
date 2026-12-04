namespace OttoOdder.ContentService.API.DTOs;

//DTOs for at starte en quiz session og vælge et svar på en spørgsmål
public record StartSessionRequest(Guid QuizId);
public record StartSessionResponse(Guid SessionId);
public record SelectAnswerRequest(Guid QuestionId, Guid AnswerId);
public record PlayQuestionDto(Guid Id, string Text, List<PlayAnswerDto> Answers, int TotalQuestions = 0, int QuestionNumber = 0);
public record PlayAnswerDto(Guid Id, string Text);
public record PlayFeedbackDto(bool GuestWasRight, string RightAnswerText, string FactText);
public record PlayScoreDto(int CorrectCount, int TotalQuestions, int Percent);