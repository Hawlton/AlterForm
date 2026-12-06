namespace AlterForm.Shared.Domain.Enums;

public enum ConfigKey
{
    size_limit = 0,
    pixel_limit = 1,
    tag_limit = 2,
    post_rate_limit = 3,
    comment_rate_limit = 4,
    message_rate_limit = 5,
    comment_limit = 6,
    Theme = 7
}

public enum ContentKind
{
    Artwork = 1,
    // Merchandise = 2,
    // SocialPost = 3,
    // SocialEvent = 4,
    Video = 5,
    Audio = 6,
    Text = 7
}

public enum ContentVisibility
{
    Public = 0,
    FollowersOnly = 1,
    Private = 2,
}

public enum MaturityRating
{
    General = 0,
    Mature = 1,
    Adult = 2,
    Extreme = 3,
}

public enum ContentModeration 
{
    Ok = 0,
    PendingReview = 1,
    Quarantined = 2,
    Removed = 3,
}

public enum UserModeration
{
    Nominal = 0,
    UploadDisabled = 1,
    InteractionDisabled = 2,
    ReadOnly = 3,
    LoginDisabled = 4,
    TagCreationDisabled = 5,

}

public enum TagKind
{
    General = 0,
    Species = 1,
    Character = 2,
    Creator = 3,
    Franchise = 4,
    Medium = 5,
    Meta = 6,
    Warning = 7,
}

public enum TagSource
{
    Author = 0,
    Moderator = 1,
    Implication = 2,
    System = 3,
}