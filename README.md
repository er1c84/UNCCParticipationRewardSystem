# Group One Project

## Team Members
- Contributor 1 - Contributor 1
- er1c84 - er1c84
- Contributor 2 - Contributor 2
- Contributor 3 - Contributor 3

## Problem Statement
Create a campus achievement system to motivate students to participate in on-campus activities. 

The Campus Achievement System will help students track participation throughout the campus. It will help campus organizations record or verify student participation and manage activities that count towards achievements. Activities or achievements can be assigned a point value that is rewarded to students for completing/attending said events. Points can be redeemed for campus-related rewards. 

## Noun / Noun Phrases List:
- Campus Achievement System
- Students
- On-campus activities
- Activities
- Campus organizations
- Student Participation
- Achievements
- Point value
- Events
- Campus-related rewards
- Campus

## Combined:
- Campus Achievement System
- Students
- On-campus activities / Activities
- Events
- Student Participation
- Campus organizations
- Achievements
- Point value
- Campus-related rewards (rewards)
- Campus

## Keep as a class:
- Student : Needed for storing individual student data and tracking amount of points accumulated. 
- Event : Needs to be kept as a class as it will house a list of activities present at the event. Will house data such as location, active/upcoming, associated org, etc. 
- Activity : Needs to be kept as class to store descriptions of activity and points reward. 
- Student Participation : Needs to be kept as a class to associate the Student and Activity classes. 
- Reward : Kept as a class to store data such as points required, available, etc. 
- Achievement : Will reward points for completing certain amount of activities, or other tasks not necesarrily related to a specific event. Needs to be kept as a class to store data such as description, points reward, etc.
- Organization : Needs to be kept as a class to store information such as description of org, important org personnel, and contact informaition.

## Reclassify as an attribute:
- Point value: Does not need to fleshed out as a class as it does not contain any behaviors to be implemented. Will be reclassified as an attribute of Activity class.

## Remove with reasoning:
- Campus Achievement System : Does not need to be a class, this is more the title of the entire project. Could be synonomous with system? 
- Campus : Does not need to be a class as there is only one instance of the Campus and all events are tied to the sole UNCC campus.


