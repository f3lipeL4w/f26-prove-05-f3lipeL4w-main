**CSE 212 – Programming with Data Structures**

**W05 Prove – Response Document**

------------------------------------------

_It is a violation of BYU-Idaho Honor Code to post or share this document with others or to post it online.  Storage into a personal and private repository (e.g. private GitHub repository, unshared Google Drive folder) is acceptable._

------------------------------------------

**Question 1:** From Part 1, how did you answer the interview question for the Set Operations problem (should be no more than 30 seconds if spoken aloud)?

A set stores unique values and supports fast membership checks. For intersection, I would iterate through one set and add each value to a result set only if the other set contains it. For union, I would add every value from both sets to a new set; duplicates are automatically ignored.

**Question 2:** From Part 2, how did you answer the interview question for the Find Pairs problem (should be no more than 30 seconds if spoken aloud)?

I would put all words into a HashSet so checking whether a reversed word exists is fast on average. Then I would scan the words, look for each word's reverse, and record the pair when found. I would skip words with identical letters and remove matched words so each pair is returned only once. This takes O(n) expected time.

------------------------------------------

_Remember: Make sure all of your changes are committed and pushed to the `main` branch of your_ **prove-05-[username]** _repository_

_Also, submit this document and a link to your repository in I-Learn_
