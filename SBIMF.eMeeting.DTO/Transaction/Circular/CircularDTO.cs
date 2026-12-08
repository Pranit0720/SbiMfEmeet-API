using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.Circular
{
    //internal class CircularDTO
    //{
    //}

    public class InsertCircularResolutionRequestDto
    {
        public Guid ForumId { get; set; }
        public string CircularTitle { get; set; }
        public string CircularFile { get; set; }
        public string IsApproved { get; set; }
        public Guid? CheckerId { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public string? CircularResolutionNumber { get; set; }
        public DateTime EndDate { get; set; }
        public string? EncryptionKey { get; set; }
        public string? CircularUser { get; set; }
    }





    public class CircularResolutionDto
    {
        public Guid CircularId { get; set; }
        public string CircularResolutionNumber { get; set; }
        public DateTime EndDate { get; set; }
        public Guid ForumId { get; set; }
        public string ForumName { get; set; }
        public string CircularTitle { get; set; }
        public string CircularFile { get; set; }
        public Guid? CheckerId { get; set; }
        public string IsApproved { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public Guid? DeletedBy { get; set; }
        public DateTime? DeletedOn { get; set; }
        public string EncryptionKey { get; set; }
    }



    public class UpdateCircularResolutionRequest
    {
        public Guid CircularId { get; set; }
        public Guid ForumId { get; set; }
        public string CircularTitle { get; set; }
        public string CircularFile { get; set; }
        public Guid? CheckerId { get; set; }
        public string IsApproved { get; set; }
        public Guid UpdatecBy { get; set; }
        public string CircularResolutionNumber { get; set; }
        public DateTime EndDate { get; set; }
        public string? CircularImage { get; set; }
    }


    public class GetCircularResolutionRequest
    {
        public Guid ForumId { get; set; }
    }




    public class CircularResolutionDetailsDto
    {
        public Guid CircularId { get; set; }
        public string CircularResolutionNumber { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid ForumId { get; set; }
        public string ForumName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CircularTitle { get; set; }
        public string CircularFile { get; set; }
        public Guid CheckerId { get; set; }
        public string IsApproved { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? DeletedBy { get; set; }
        public DateTime? DeletedOn { get; set; }
        public string CircularUser { get; set; }
        public string EncryptionKey { get; set; }
    }




    public class GetCircularByIdRequestDTO
    {
        public Guid CircularId { get; set; }
    }


    public class deleteCircularRequest
    {
        public Guid circularId { get; set; }
        public Guid deletedBy { get; set; }
    }

    public class CircularResolutionFeedbackDTO
    {
        public Guid CircularId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Prefix { get; set; }
        public string UserVote { get; set; }
        public string Comments { get; set; }
        public DateTime VotedOn { get; set; }
        public string CircularTitle { get; set; }
        public string CircularFile { get; set; }
        public string CircularResolutionNumber { get; set; }
        public string EncryptionKey { get; set; }
    }
    public class CircularResolutionFeedbackForViewDTO
    {
        public Guid CircularId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Prefix { get; set; }
        public string UserVote { get; set; }
        public string Comments { get; set; }
        public DateTime VotedOn { get; set; }
        public string CircularTitle { get; set; }
        public string CircularFile { get; set; }
        public string CircularResolutionNumber { get; set; }
        public string ForumName { get; set; }
        public DateTime? MajorityApprovalDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string EncryptionKey { get; set; }
    }

    public class CircularResolutionByForumDTO
    {
        public Guid CircularId { get; set; }
        public string CircularResolutionNumber { get; set; }
        public DateTime EndDate { get; set; }
        public Guid ForumId { get; set; }
        public string ForumName { get; set; }
        public string CircularTitle { get; set; }
        public string CircularFile { get; set; }
        public Guid CheckerId { get; set; }
        public string IsApproved { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? DeletedBy { get; set; }
        public DateTime? DeletedOn { get; set; }
        public string EncryptionKey { get; set; }
    }



}
