using CmdTrainer.Models;

namespace CmdTrainer.Data;

public static class GitExercises {
    public static List<Exercise> All = [

        new Exercise {
            Prompt = "Merge branch dev1 into master",
            Hint = "git checkout <target_branch> && git merge <branch_to_merge_in>",
            Answers = {
                "git checkout master && git merge dev1",
                "git switch master && git merge dev1"
            }
        },

        new Exercise {
            Prompt = "Commit staged changes with a message",
            Hint = "git commit -m \"...\"",
            Answers = {
                "git commit -m \"message\""
            }
        },

        new Exercise {
            Prompt = "Switch to an existing branch called dev",
            Hint = "git switch <branch>",
            Answers = {
                "git switch dev",
                "git checkout dev"
            }
        },

        new Exercise {
            Prompt = "Create a new branch called feature/login based off master",
            Hint = "git switch -c <new> <base>",
            Answers = {
                "git checkout -b feature/login master",
                "git switch -c feature/login master"
            }
        },

        new Exercise {
            Prompt = "Pull the latest changes from origin for the current branch",
            Hint = "git pull [remote]",
            Answers = {
                "git pull",
                "git pull origin"
            }
        },

        new Exercise {
            Prompt = "Push the current branch to origin",
            Hint = "git push [remote]",
            Answers = {
                "git push",
                "git push origin"
            }
        },

        new Exercise {
            Prompt = "Stash uncommitted changes",
            Hint = "git stash ...",
            Answers = {
                "git stash",
                "git stash push"
            }
        },

        new Exercise {
            Prompt = "Reapply the most recently stashed changes",
            Hint = "git stash pop|apply",
            Answers = {
                "git stash pop",
                "git stash apply"
            }
        },

        new Exercise {
            Prompt = "Add a lightweight tag called v1.0.0 to the current commit",
            Hint = "git tag <name>",
            Answers = {
                "git tag v1.0.0"
            }
        },

        new Exercise {
            Prompt = "Push all local tags to origin",
            Hint = "git push --tags",
            Answers = {
                "git push --tags",
                "git push origin --tags"
            }
        },

        new Exercise {
            Prompt = "Reset the current branch hard to commit abc123",
            Hint = "git reset --hard <commit>",
            Answers = {
                "git reset --hard abc123"
            }
        }
    ];
}
